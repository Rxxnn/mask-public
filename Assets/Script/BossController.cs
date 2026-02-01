using UnityEngine;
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
    [SerializeField] private Dialogue phase2Dialogue; // Phase1->Phase2
    [SerializeField] private Dialogue deathDialogue;  // Phase2->Death

    [Header("自动阶段计时（秒）")]
    [SerializeField] private float phase1ToPhase2Time = 10f;
    [SerializeField] private float phase2ToDeathTime = 12f;

    [Header("攻击间隔设置")]
    [SerializeField] private float phase1AttackInterval = 0.5f;
    [SerializeField] private float phase2SpiralInterval = 2f;
    [SerializeField] private float phase2HomingInterval = 6f;

    [Header("UI - 血量两颗心")]
    [SerializeField] private Image heart1;
    [SerializeField] private Image heart2;
    [SerializeField] private Sprite heartSprite; 

    private Dictionary<BossStateType, BossState> states;
    private BossState currentState;

    private bool isDialoguePlaying = false;
    private bool isDead = false;

    private float stateTimer = 0f;
    private bool phase1Triggered = false;
    private bool phase2Triggered = false;

    private void Start()
    {
        // 初始化心数为2
        hearts = Mathf.Clamp(hearts, 0, 2);
        InitializeStates();
        TransitionToState(BossStateType.Intro);
        UpdateHeartsUI();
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
    /// 计时切阶段：Phase1(10s)->对话->Phase2；Phase2(12s)->对话->Death
    /// 且“过一阶段少一颗心”
    /// </summary>
    private void CheckPhaseTransitionByTime()
    {
        if (currentState == null) return;

        // 如果心=0 或者已经死了，直接走 Death
        if (!isDead && hearts <= 0 && currentState.StateType != BossStateType.Death)
        {
            isDead = true;
            PlayDialogueAndTransition(deathDialogue, BossStateType.Death);
            return;
        }

        // Phase1 -> Phase2
        if (!isDead && currentState.StateType == BossStateType.Phase1 && !phase1Triggered)
        {
            if (stateTimer >= phase1ToPhase2Time)
            {
                phase1Triggered = true;

                // 过阶段少一颗心
                LoseOneHeart();

                PlayDialogueAndTransition(phase2Dialogue, BossStateType.Phase2);
                return;
            }
        }

        // Phase2 -> Death
        if (!isDead && currentState.StateType == BossStateType.Phase2 && !phase2Triggered)
        {
            if (stateTimer >= phase2ToDeathTime)
            {
                phase2Triggered = true;

                // 过阶段少一颗心（到0）
                LoseOneHeart();

                isDead = true;
                PlayDialogueAndTransition(deathDialogue, BossStateType.Death);
                return;
            }
        }
    }

    private void PlayDialogueAndTransition(Dialogue dialogue, BossStateType targetState)
    {
        // 没有对话：直接切
        if (dialogue == null)
        {
            TransitionToState(targetState);
            return;
        }

        // 没有 DialogueManager：直接切（level 场景常见）
        if (DialogueManager.Instance == null)
        {
            Debug.LogWarning("[BossController] DialogueManager missing, skip dialogue -> " + targetState);
            TransitionToState(targetState);
            return;
        }

        isDialoguePlaying = true;
        DialogueManager.Instance.StartDialogue(dialogue, () =>
        {
            isDialoguePlaying = false;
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

        // 这里简单：每次受伤扣一颗心
        LoseOneHeart();
    }

    private void LoseOneHeart()
    {
        hearts = Mathf.Clamp(hearts - 1, 0, 2);
        UpdateHeartsUI();
        Debug.Log($"Boss lose a heart. hearts = {hearts}");
    }

    /// <summary>
    /// 两颗心UI：只用一张心图片，心没了就隐藏 Image（alpha=0）
    /// </summary>
    private void UpdateHeartsUI()
    {
        if (heart1 == null || heart2 == null || heartSprite == null)
        {
            // 不强制报错，避免你没做UI也能跑
            return;
        }

        heart1.sprite = heartSprite;
        heart2.sprite = heartSprite;

        SetImageVisible(heart1, hearts >= 1);
        SetImageVisible(heart2, hearts >= 2);
    }

    private void SetImageVisible(Image img, bool visible)
    {
        Color c = img.color;
        c.a = visible ? 1f : 0f;
        img.color = c;
    }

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

        // 强制切 Phase1 子弹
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

        Vector3 originalPos = boss.Projector.transform.position;
        Vector3 randomOffset = new Vector3(Random.Range(-boss.TopSpawnRange, boss.TopSpawnRange), 0f, 0f);

        boss.Projector.transform.position = boss.TopSpawnPoint.position + randomOffset;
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

        // 强制切 Phase2 子弹
        boss.Projector.SetProjectilePrefab(boss.Phase2ProjectilePrefab);
        boss.Projector.SetProjectileSpeed(6f);
        boss.Projector.SetProjectileDamage(1);
    }

    public override void Update()
    {
        if (boss.Projector == null) return;

        spiralTimer += Time.deltaTime;
        homingTimer += Time.deltaTime;

        // 螺旋弹幕
        if (spiralTimer >= boss.Phase2SpiralInterval && !isSpiralFiring)
        {
            spiralTimer = 0f;
            isSpiralFiring = true;
            boss.StartCoroutine(FireSpiralBurst());
        }

        // 少量追踪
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
        boss.Projector.transform.position += new Vector3(Random.Range(-3f, 3f), 0f, 0f);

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
