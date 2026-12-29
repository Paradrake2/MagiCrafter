using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private float currentHealthStat;
    private StatCollection floorStats;
    private Animator anim;
    public Vector2Int Cell { get; private set; }
    public float CurrentHealth => currentHealthStat;
    public float MaxHealth => Mathf.Max(1, GetStat("Health"));
    public bool IsDead => currentHealthStat <= 0;
    public ElementType Affinity => enemyData != null ? enemyData.affinity : ElementType.None;
    public void Initialize(int floor) => Initialize(floor, enemyData, Cell);
    public void Initialize(int floor, EnemyData data, Vector2Int cell)
    {
        enemyData = data;
        Cell = cell;
        var temporary = data == null ? ScriptableObject.CreateInstance<EnemyData>() : data;
        if (floorStats != null) floorStats.DestroyRuntimeCollection();
        floorStats = temporary.GetFloorStats(floor);
        if (data == null) Destroy(temporary);
        currentHealthStat = MaxHealth;
        anim = GetComponent<Animator>();
    }
    private void OnDestroy() { if (floorStats != null) floorStats.DestroyRuntimeCollection(); }
    public float GetStat(string name) => floorStats != null ? floorStats.GetStat(name) : 0;
    public void TakeDamage(float damage) => currentHealthStat = Mathf.Max(0, currentHealthStat - Mathf.Max(0, damage));
    public void Play(string state)
    {
        if (anim != null && anim.runtimeAnimatorController != null && anim.HasState(0, Animator.StringToHash(state)))
            anim.Play(state, 0, 0f);
    }
}
