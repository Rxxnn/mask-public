using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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
    [Header("基础属性")]
    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float currentHealth;

    [Header("弹幕系统")]
    [SerializeField] private Projector projector;
    [SerializeField] private Transform topSpawnPoint; // 地图上方的子弹生成点
    [SerializeField] private float topSpawnRange = 5f; // 地图上方子弹生成点的范围

    [Header("阶段设置")]
    [SerializeField] private float phase2Threshold = 50; // 第二阶段的生命值阈值

    [Header("对话设置")]
    [SerializeField] private Dialogue phase2Dialogue; // 进入第二阶段的对话
    [SerializeField] private Dialogue deathDialogue; // Boss死亡时的对话

    [Header("攻击间隔设置")]
    [SerializeField] private float phase1AttackInterval = 0.5f;
    [SerializeField] private float phase2SpiralInterval = 2f;
    [SerializeField] private float phase2HomingInterval = 4f;

    private Dictionary<BossStateType, BossState> states;
    private BossState currentState;
    private bool isDialoguePlaying = false;
    private bool isPhase2Entered = false;
    private bool isDead = false;

    private void Start()
    {
        currentHealth = maxHealth;
        InitializeStates();
        TransitionToState(BossStateType.Intro);
    }

    private void InitializeStates()
    {
        states = new Dictionary<BossStateType, BossState>
        {
            { BossStateType.Intro, new IntroState(this) },
            { BossStateType.Phase1, new Phase1State(this) },
            { BossStateType.Phase2, new Phase2State(this) },
            { BossStateType.Death, new DeathState(this) }
        };
    }

    private void Update()
    {
        // 检查阶段转换
        CheckPhaseTransition();

        // 仅当没有对话播放时才更新当前状态
        if (!isDialoguePlaying && currentState != null)
        {
            currentState.Update();
        }
    }

    private void FixedUpdate()
    {
        // 仅当没有对话播放时才执行当前状态的FixedUpdate
        if (!isDialoguePlaying && currentState != null)
        {
            currentState.FixedUpdate();
        }
    }

    public void TransitionToState(BossStateType stateType)
    {
        if (currentState != null)
        {
            currentState.Exit();
        }

        currentState = states[stateType];
        currentState.Enter();
    }

    private void CheckPhaseTransition()
    {
        // 检查死亡
        if (currentHealth <= 0 && currentState.StateType != BossStateType.Death && !isDead)
        {
            PlayDialogueAndTransition(deathDialogue, BossStateType.Death);
            isDead = true;
            return;
        }

        // 检查第二阶段
        if (currentHealth <= phase2Threshold && !isPhase2Entered && !isDead)
        {
            isPhase2Entered = true;
            PlayDialogueAndTransition(phase2Dialogue, BossStateType.Phase2);
            return;
        }

        // 检查第一阶段（初始阶段）
        if (currentHealth > phase2Threshold && currentState.StateType != BossStateType.Phase1 && !isDead)
        {
            TransitionToState(BossStateType.Phase1);
        }
    }

    private void PlayDialogueAndTransition(Dialogue dialogue, BossStateType targetState)
    {
        if (dialogue != null)
        {
            isDialoguePlaying = true;
            // 使用带有回调的StartDialogue方法
            DialogueManager.Instance.StartDialogue(dialogue, () =>
            {
                isDialoguePlaying = false;
                // 对话结束后进入目标状态
                TransitionToState(targetState);
            });
        }
        else
        {
            // 如果没有对话，直接进入目标状态
            TransitionToState(targetState);
        }
    }

    // 受伤方法
    public void TakeDamage(int damage)
    {
        if (currentState.StateType == BossStateType.Death) return;

        currentHealth -= damage;
        Debug.Log("Boss took damage! Health: " + currentHealth);
    }

    // 绘制生命值条（调试用）
    private void OnGUI()
    {
        float barWidth = 200f;
        float barHeight = 20f;
        float x = Screen.width / 2 - barWidth / 2;
        float y = 50f;

        // 背景条
        GUI.Box(new Rect(x, y, barWidth, barHeight), "");

        // 生命值条
        float healthPercentage = currentHealth / maxHealth;
        GUI.Box(new Rect(x, y, barWidth * healthPercentage, barHeight), "Boss Health: " + Mathf.Round(currentHealth));

        // 阶段指示器
        if (currentHealth <= phase2Threshold)
        {
            GUI.Label(new Rect(x, y - 20, barWidth, 20), "Phase 2");
        }
        else
        {
            GUI.Label(new Rect(x, y - 20, barWidth, 20), "Phase 1");
        }
    }

    // 属性访问器
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public Projector Projector => projector;
    public Transform TopSpawnPoint => topSpawnPoint;
    public float TopSpawnRange => topSpawnRange;
    public bool IsDialoguePlaying => isDialoguePlaying;
    public BossStateType CurrentStateType => currentState?.StateType ?? BossStateType.Intro;
    public float Phase1AttackInterval => phase1AttackInterval;
    public float Phase2SpiralInterval => phase2SpiralInterval;
    public float Phase2HomingInterval => phase2HomingInterval;
}

// 抽象状态类
public abstract class BossState
{
    protected BossController boss;
    public abstract BossStateType StateType { get; }

    protected BossState(BossController boss)
    {
        this.boss = boss;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void FixedUpdate();
    public abstract void Exit();
}

// 入场状态
public class IntroState : BossState
{
    public override BossStateType StateType => BossStateType.Intro;
    private float timer = 0f;
    private float introDuration = 2f;

    public IntroState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        timer = 0f;
        Debug.Log("Boss Entering Intro State");
    }

    public override void Update()
    {
        timer += Time.deltaTime;
        if (timer >= introDuration)
        {
            // 入场结束，进入第一阶段
            Debug.Log("Boss Intro Complete, Entering Phase 1");
            boss.TransitionToState(BossStateType.Phase1);
        }
    }

    public override void FixedUpdate() { }

    public override void Exit() { }
}

// 第一阶段状态
public class Phase1State : BossState
{
    public override BossStateType StateType => BossStateType.Phase1;
    private float attackTimer = 0f;

    public Phase1State(BossController boss) : base(boss) { }

    public override void Enter()
    {
        attackTimer = 0f;
        Debug.Log("Boss Entering Phase 1");
    }

    public override void Update()
    {
    }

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
        if (boss.TopSpawnPoint == null) return;
        // 保存原始位置
        Vector3 originalPosition = boss.Projector.transform.position;


        // 设置发射位置为地图上方的随机位置
        Vector3 randomOffset = new Vector3(Random.Range(-boss.TopSpawnRange, boss.TopSpawnRange), 0f, 0f);
        boss.Projector.transform.position = boss.TopSpawnPoint.position + randomOffset;

        boss.Projector.FireDirect(Vector2.down);

        // 恢复原始位置
        boss.Projector.transform.position = originalPosition;
    }

    public override void Exit() { }
}

// 第二阶段状态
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
        Debug.Log("Boss Entering Phase 2");

        // 增加子弹速度
        boss.Projector.SetProjectileSpeed(6f);
    }

    public override void Update()
    {
        spiralTimer += Time.deltaTime;
        homingTimer += Time.deltaTime;

        // 螺旋弹幕攻击
        if (spiralTimer >= boss.Phase2SpiralInterval && !isSpiralFiring)
        {
            spiralTimer = 0f;
            isSpiralFiring = true;
            boss.StartCoroutine(FireSpiralBurst());
        }

        // 偶尔发射追踪子弹
        if (homingTimer >= boss.Phase2HomingInterval)
        {
            homingTimer = 0f;
            FireHomingMissile();
        }
    }

    public override void FixedUpdate()
    {
    }


    private IEnumerator FireSpiralBurst()
    {
        // 发射螺旋弹幕
        boss.Projector.FireSpiral(Vector2.down, 12);
        yield return new WaitForSeconds(1f);
        isSpiralFiring = false;
    }

    private void FireHomingMissile()
    {
        // 随机位置发射一枚追踪子弹
        Vector3 originalPosition = boss.Projector.transform.position;
        float randomX = Random.Range(-3f, 3f);
        boss.Projector.transform.position += new Vector3(randomX, 0, 0);

        boss.Projector.FireHoming(1, 0f);

        // 恢复原始位置
        boss.Projector.transform.position = originalPosition;
    }

    public override void Exit()
    {
    }
}


// 死亡状态
public class DeathState : BossState
{
    public override BossStateType StateType => BossStateType.Death;
    private float deathTimer = 0f;
    private float deathDuration = 3f;
    private bool isDead = false;

    public DeathState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        deathTimer = 0f;
        isDead = false;
        Debug.Log("Boss Entering Death State");


    }

    public override void Update()
    {
        if (!isDead)
        {
            deathTimer += Time.deltaTime;
            if (deathTimer >= deathDuration)
            {
                isDead = true;
                Debug.Log("Boss Defeated!");

                // 可以在这里添加死亡动画、效果和奖励

                // 销毁Boss对象
                GameObject.Destroy(boss.gameObject, 1f);
            }
        }
    }

    public override void FixedUpdate() { }

    public override void Exit() { }
}