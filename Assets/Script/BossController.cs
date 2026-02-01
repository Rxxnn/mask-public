using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

// Boss状态枚举
public enum BossStateType
{
    Intro,
    Phase1,
    Phase2,
    Death
}

public class BossController : MonoBehaviour
{
    [Header("两颗心（阶段血量）")]
    [SerializeField] private int hearts = 2; // 2 -> 1 -> 0
    [SerializeField] private bool allowDamage = false; // 如果你暂时不想让玩家打掉血，就保持 false

    [Header("弹幕系统")]
    [SerializeField] private BulletProjector projector;
    [SerializeField] private Transform topSpawnPoint;
    [SerializeField] private float topSpawnRange = 5f;

    [Header("阶段子弹预设")]
    [SerializeField] private GameObject phase1ProjectilePrefab; // Knife
    [SerializeField] private GameObject phase2ProjectilePrefab; // fork

    [Header("对话设置")]
    [SerializeField] private Dialogue battleStartDialogue; // enter game
    [SerializeField] private Dialogue phase2Dialogue; // Phase1->Phase2
    [SerializeField] private Dialogue deathDialogue;  // Phase2->Death

    [Header("自动阶段计时（秒）")]
    [SerializeField] private float phase1ToPhase2Time = 10f;
    [SerializeField] private float phase2ToDeathTime = 12f;

    [Header("攻击间隔设置")]
    [SerializeField] private float phase1AttackInterval = 0.5f;
    [SerializeField] private float phase2SpiralInterval = 2f;
    [SerializeField] private float phase2HomingInterval = 6f;

    // =========================
    // ✅ 只改动：Boss头上的两颗心显示
    // =========================
    [Header("UI - Boss头上两颗心（拖图片到这里）")]
    [SerializeField] private Sprite heartSprite; // 你把心形图片拖到这里（同一张图给两颗心用）
    [SerializeField] private Vector3 heartsWorldOffset = new Vector3(0f, 1.6f, 0f); // 心在Boss头上的偏移
    [SerializeField] private float heartsScale = 0.01f;   // World Space UI缩放（按你项目单位可调）
    [SerializeField] private float heartSize = 80f;       // 每颗心的UI大小（像素）
    [SerializeField] private float heartSpacing = 90f;    // 两颗心之间的间距（像素）

    private Canvas heartsCanvas;
    private RectTransform heartsRoot;
    private Image heart1;
    private Image heart2;

    // =========================

    private Dictionary<BossStateType, BossState> states;
    private BossState currentState;

    private bool isDialoguePlaying = false;
    private bool isDead = false;

    private float stateTimer = 0f;
    private bool phase1Triggered = false;
    private bool phase2Triggered = false;

    private bool battleStartPlayed = false;

    private void Start()
    {
        hearts = Mathf.Clamp(hearts, 0, 2);

        InitializeStates();


        TransitionToState(BossStateType.Intro);
        TryPlayBattleStartDialogueThenBegin();
    }

    private void LateUpdate()
    {
        // ✅ 让心始终跟着Boss头上
        if (heartsCanvas != null)
        {
            heartsCanvas.transform.position = transform.position + heartsWorldOffset;
        }
    }

    private void TryPlayBattleStartDialogueThenBegin()
    {
        if (battleStartPlayed)
        {
            BeginBattle();
            return;
        }

        battleStartPlayed = true;

        if (battleStartDialogue == null)
        {
            BeginBattle();
            return;
        }

        if (DialogueManager.Instance == null)
        {
            Debug.LogWarning("[BossController] DialogueManager missing, skip battleStartDialogue.");
            BeginBattle();
            return;
        }

        isDialoguePlaying = true;
        DialogueManager.Instance.StartDialogue(battleStartDialogue, () =>
        {
            isDialoguePlaying = false;

            CreateHeartsUIIfNeeded();
            UpdateHeartsUI();
            
            BeginBattle();
        });
    }

    private void BeginBattle()
    {
        phase1Triggered = false;
        phase2Triggered = false;
        isDead = false;
        stateTimer = 0f;

        TransitionToState(BossStateType.Intro);
    }

    private void InitializeStates()
    {
        states = new Dictionary<BossStateType, BossState>
        {
            { BossStateType.Intro,  new IntroState(this)  },
            { BossStateType.Phase1, new Phase1State(this) },
            { BossStateType.Phase2, new Phase2State(this) },
            { BossStateType.Death,  new DeathState(this)  }
        };
    }

    private void Update()
    {
        if (!isDialoguePlaying && currentState != null)
            stateTimer += Time.deltaTime;

        CheckPhaseTransitionByTime();

        if (!isDialoguePlaying && currentState != null)
            currentState.Update();
    }

    private void FixedUpdate()
    {
        if (!isDialoguePlaying && currentState != null)
            currentState.FixedUpdate();
    }

    public void TransitionToState(BossStateType stateType)
    {
        if (currentState != null) currentState.Exit();
        currentState = states[stateType];
        stateTimer = 0f;
        currentState.Enter();
    }

    /// <summary>
    /// ✅ Phase1(10s)->对话结束后扣一颗心->Phase2
    /// ✅ Phase2(12s)->对话结束后扣一颗心->Death
    /// </summary>
    private void CheckPhaseTransitionByTime()
    {
        if (currentState == null) return;

        // hearts=0 或已死：直接走 Death（对话结束后扣心的逻辑会让它在阶段转换时扣到0）
        if (!isDead && hearts <= 0 && currentState.StateType != BossStateType.Death)
        {
            isDead = true;
            PlayDialogueAndTransition(deathDialogue, BossStateType.Death, null);
            return;
        }

        // Phase1 -> Phase2
        if (!isDead && currentState.StateType == BossStateType.Phase1 && !phase1Triggered)
        {
            if (stateTimer >= phase1ToPhase2Time)
            {
                phase1Triggered = true;

                // ✅ 改：对话结束之后再扣心
                PlayDialogueAndTransition(phase2Dialogue, BossStateType.Phase2, () =>
                {
                    LoseOneHeart(); // 2 -> 1
                });
                return;
            }
        }

        // Phase2 -> Death
        if (!isDead && currentState.StateType == BossStateType.Phase2 && !phase2Triggered)
        {
            if (stateTimer >= phase2ToDeathTime)
            {
                phase2Triggered = true;

                // ✅ 改：对话结束之后再扣心（1 -> 0）
                isDead = true;
                PlayDialogueAndTransition(deathDialogue, BossStateType.Death, () =>
                {
                    LoseOneHeart(); // 1 -> 0
                });
                return;
            }
        }
    }

    /// <summary>
    /// ✅ 新增：支持“对话结束后先做一件事（比如扣心），再切状态”
    /// </summary>
    private void PlayDialogueAndTransition(Dialogue dialogue, BossStateType targetState, Action onDialogueFinished)
    {
        if (dialogue == null)
        {
            onDialogueFinished?.Invoke();
            TransitionToState(targetState);
            return;
        }

        if (DialogueManager.Instance == null)
        {
            Debug.LogWarning("[BossController] DialogueManager missing, skip dialogue -> " + targetState);
            onDialogueFinished?.Invoke();
            TransitionToState(targetState);
            return;
        }

        isDialoguePlaying = true;
        DialogueManager.Instance.StartDialogue(dialogue, () =>
        {
            isDialoguePlaying = false;
            onDialogueFinished?.Invoke();
            TransitionToState(targetState);
        });
    }

    /// <summary>
    /// 如果你以后想让玩家能打 Boss，可以调用这个
    /// </summary>
    public void TakeDamage(int damage)
    {
        if (!allowDamage) return;
        if (currentState != null && currentState.StateType == BossStateType.Death) return;

        LoseOneHeart();
    }

    private void LoseOneHeart()
    {
        hearts = Mathf.Clamp(hearts - 1, 0, 2);
        UpdateHeartsUI();
        Debug.Log($"Boss lose a heart. hearts = {hearts}");
    }

    // =========================
    // Boss头上的两颗心显示（自动生成 + 更新）
    // =========================

    private void CreateHeartsUIIfNeeded()
    {
        // 没拖 sprite：也允许跑，只是不显示心
        // 但我们仍然创建，方便你之后拖图就能显示
        GameObject canvasGO = new GameObject("BossHeartsCanvas");
        canvasGO.transform.SetParent(transform);
        canvasGO.transform.position = transform.position + heartsWorldOffset;
        canvasGO.transform.rotation = Quaternion.identity;
        canvasGO.transform.localScale = Vector3.one * heartsScale;

        heartsCanvas = canvasGO.AddComponent<Canvas>();
        heartsCanvas.renderMode = RenderMode.WorldSpace;
        heartsCanvas.sortingOrder = 999; // 尽量在前面

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor = 1f;

        canvasGO.AddComponent<GraphicRaycaster>(); // 有无都行

        GameObject rootGO = new GameObject("Root");
        rootGO.transform.SetParent(canvasGO.transform, false);
        heartsRoot = rootGO.AddComponent<RectTransform>();
        heartsRoot.sizeDelta = new Vector2(heartSize * 2f + heartSpacing, heartSize);

        heart1 = CreateHeartImage("Heart1", heartsRoot, new Vector2(-heartSpacing * 0.5f, 0f));
        heart2 = CreateHeartImage("Heart2", heartsRoot, new Vector2(+heartSpacing * 0.5f, 0f));
    }

    private Image CreateHeartImage(string name, RectTransform parent, Vector2 anchoredPos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(heartSize, heartSize);
        rt.anchoredPosition = anchoredPos;

        Image img = go.AddComponent<Image>();
        img.raycastTarget = false;
        return img;
    }

    private void UpdateHeartsUI()
    {
        if (heart1 == null || heart2 == null) return;

        // sprite 未设置：就隐藏
        if (heartSprite == null)
        {
            SetImageVisible(heart1, false);
            SetImageVisible(heart2, false);
            return;
        }

        heart1.sprite = heartSprite;
        heart2.sprite = heartSprite;

        // hearts: 2 => 两颗都亮；1 => 只亮一颗；0 => 全没
        SetImageVisible(heart1, hearts >= 1);
        SetImageVisible(heart2, hearts >= 2);
    }

    private void SetImageVisible(Image img, bool visible)
    {
        Color c = img.color;
        c.a = visible ? 1f : 0f;
        img.color = c;
    }

    // =========================

    // ===== 给状态类用的访问器 =====
    public BulletProjector Projector => projector;
    public Transform TopSpawnPoint => topSpawnPoint;
    public float TopSpawnRange => topSpawnRange;

    public GameObject Phase1ProjectilePrefab => phase1ProjectilePrefab;
    public GameObject Phase2ProjectilePrefab => phase2ProjectilePrefab;

    public float Phase1AttackInterval => phase1AttackInterval;
    public float Phase2SpiralInterval => phase2SpiralInterval;
    public float Phase2HomingInterval => phase2HomingInterval;
}

// -------------------- 抽象状态类 --------------------
public abstract class BossState
{
    protected BossController boss;
    public abstract BossStateType StateType { get; }

    protected BossState(BossController boss) { this.boss = boss; }

    public abstract void Enter();
    public abstract void Update();
    public abstract void FixedUpdate();
    public abstract void Exit();
}

// -------------------- 入场 --------------------
public class IntroState : BossState
{
    public override BossStateType StateType => BossStateType.Intro;
    private float timer = 0f;
    private float introDuration = 2f;

    public IntroState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        timer = 0f;
    }

    public override void Update()
    {
        timer += Time.deltaTime;
        if (timer >= introDuration)
            boss.TransitionToState(BossStateType.Phase1);
    }

    public override void FixedUpdate() { }
    public override void Exit() { }
}

// -------------------- Phase1 --------------------
public class Phase1State : BossState
{
    public override BossStateType StateType => BossStateType.Phase1;
    private float attackTimer = 0f;

    public Phase1State(BossController boss) : base(boss) { }

    public override void Enter()
    {
        attackTimer = 0f;

        if (boss.Projector == null)
        {
            Debug.LogError("[Phase1] Projector is NULL");
            return;
        }

        if (boss.Phase1ProjectilePrefab == null)
            Debug.LogError("[Phase1] Phase1ProjectilePrefab (Knife) is NULL");

        boss.Projector.SetProjectilePrefab(boss.Phase1ProjectilePrefab);
        boss.Projector.SetProjectileSpeed(5f);
        boss.Projector.SetProjectileDamage(1);
    }

    public override void Update() { }

    public override void FixedUpdate()
    {
        attackTimer += Time.fixedDeltaTime;
        if (attackTimer >= boss.Phase1AttackInterval)
        {
            attackTimer = 0f;
            FireFromTop();
        }
    }

    private void FireFromTop()
    {
        if (boss.Projector == null) return;
        if (boss.TopSpawnPoint == null)
        {
            Debug.LogError("[Phase1] TopSpawnPoint NULL - will not fire");
            return;
        }

        Camera cam = Camera.main;
        if (cam == null) return;

        float camHeight = 2f * cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        float left = cam.transform.position.x - camWidth / 2f;
        float right = cam.transform.position.x + camWidth / 2f;

        float randomX = UnityEngine.Random.Range(left, right);
        Vector3 spawnPos = new Vector3(randomX, boss.TopSpawnPoint.position.y, 0f);

        Vector3 originalPos = boss.Projector.transform.position;
        boss.Projector.transform.position = spawnPos;

        boss.Projector.FireDirect(Vector2.down);

        boss.Projector.transform.position = originalPos;
    }

    public override void Exit() { }
}

// -------------------- Phase2 --------------------
public class Phase2State : BossState
{
    public override BossStateType StateType => BossStateType.Phase2;

    private float spiralTimer = 0f;
    private float homingTimer = 0f;
    private bool isSpiralFiring = false;

    public Phase2State(BossController boss) : base(boss) { }

    public override void Enter()
    {
        spiralTimer = 0f;
        homingTimer = 0f;
        isSpiralFiring = false;

        if (boss.Projector == null)
        {
            Debug.LogError("[Phase2] Projector is NULL");
            return;
        }

        if (boss.Phase2ProjectilePrefab == null)
            Debug.LogError("[Phase2] Phase2ProjectilePrefab (fork) is NULL");

        boss.Projector.SetProjectilePrefab(boss.Phase2ProjectilePrefab);
        boss.Projector.SetProjectileSpeed(6f);
        boss.Projector.SetProjectileDamage(1);
    }

    public override void Update()
    {
        if (boss.Projector == null) return;

        spiralTimer += Time.deltaTime;
        homingTimer += Time.deltaTime;

        if (spiralTimer >= boss.Phase2SpiralInterval && !isSpiralFiring)
        {
            spiralTimer = 0f;
            isSpiralFiring = true;
            boss.StartCoroutine(FireSpiralBurst());
        }

        if (homingTimer >= boss.Phase2HomingInterval)
        {
            homingTimer = 0f;
            FireHomingMissile();
        }
    }

    public override void FixedUpdate() { }

    private IEnumerator FireSpiralBurst()
    {
        boss.Projector.FireSpiral(Vector2.down, 12, 0.05f);
        yield return new WaitForSeconds(0.8f);
        isSpiralFiring = false;
    }

    private void FireHomingMissile()
    {
        Vector3 original = boss.Projector.transform.position;
        boss.Projector.transform.position += new Vector3(UnityEngine.Random.Range(-3f, 3f), 0f, 0f);

        boss.Projector.FireHoming(1, 0f);

        boss.Projector.transform.position = original;
    }

    public override void Exit() { }
}

// -------------------- Death --------------------
public class DeathState : BossState
{
    public override BossStateType StateType => BossStateType.Death;
    private float deathTimer = 0f;
    private float deathDuration = 3f;
    private bool destroyed = false;

    public DeathState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        deathTimer = 0f;
        destroyed = false;
    }

    public override void Update()
    {
        if (destroyed) return;

        deathTimer += Time.deltaTime;
        if (deathTimer >= deathDuration)
        {
            destroyed = true;
            GameObject.Destroy(boss.gameObject, 1f);
        }
    }

    public override void FixedUpdate() { }
    public override void Exit() { }
}
