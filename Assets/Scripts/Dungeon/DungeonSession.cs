using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

// Scene composition root. Only Dungeon.unity opts into the dungeon loop.
[RequireComponent(typeof(Camera))]
public class DungeonSession : MonoBehaviour
{
    [SerializeField] private RoomData roomData;
    [SerializeField] private RoomEnvironment defaultEnvironment;
    [SerializeField] private RuntimeAnimatorController playerAnimator, enemyAnimator;
    [SerializeField] private Sprite playerSprite, enemySprite;
    [SerializeField] private Weapon startingWeapon;
    [SerializeField] private Equipment[] startingArmor;
    [SerializeField] private int seed = 12345;
    private Player player;
    private PlayerMovement movement;
    private Combat combat;
    private RoomGenerator room;
    private int floor = 1;
    private Material spriteMaterial;

    private void Start()
    {
        if (roomData == null)
        {
            roomData = ScriptableObject.CreateInstance<RoomData>();
            roomData.roomEnv = defaultEnvironment;
        }
        if (roomData.roomEnv == null || roomData.roomEnv.floorTile == null || roomData.roomEnv.floorTile.Length == 0 ||
            roomData.roomEnv.wallTile == null || roomData.roomEnv.wallTile.ruleTile == null)
        {
            Debug.LogError("DungeonSession needs a room environment with floor and wall tiles.");
            enabled = false;
            return;
        }
        var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader != null) spriteMaterial = new Material(shader);
        var grid = new GameObject("Dungeon Grid", typeof(Grid), typeof(RoomGenerator));
        grid.transform.SetParent(transform.parent);
        room = grid.GetComponent<RoomGenerator>();
        room.floorMap = MakeMap(grid.transform, "FloorTilemap", -2);
        room.wallMap = MakeMap(grid.transform, "WallTilemap", -1);
        var actor = MakeActor("Player", playerSprite, playerAnimator);
        player = actor.AddComponent<Player>();
        if (startingWeapon != null) player.EquipmentManager.EquipWeapon(startingWeapon);
        if (startingArmor != null)
            foreach (var item in startingArmor) if (item != null && item.EquipmentType != EquipmentType.Weapon) player.EquipmentManager.Equip(item);
        movement = actor.AddComponent<PlayerMovement>();
        combat = actor.AddComponent<Combat>();
        combat.Initialize(player, room);
        BeginFloor(true);
        GetComponent<Camera>().backgroundColor = new Color(0.035f, 0.04f, 0.055f);
    }
    private Tilemap MakeMap(Transform parent, string name, int order)
    {
        var obj = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
        obj.transform.SetParent(parent, false);
        var renderer = obj.GetComponent<TilemapRenderer>();
        renderer.sortingOrder = order;
        if (spriteMaterial != null) renderer.sharedMaterial = spriteMaterial;
        return obj.GetComponent<Tilemap>();
    }
    private GameObject MakeActor(string name, Sprite sprite, RuntimeAnimatorController controller)
    {
        var actor = new GameObject(name, typeof(SpriteRenderer), typeof(Animator));
        var renderer = actor.GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 1;
        if (spriteMaterial != null) renderer.sharedMaterial = spriteMaterial;
        actor.GetComponent<Animator>().runtimeAnimatorController = controller;
        return actor;
    }
    private Enemy SpawnEnemy(Vector2Int cell, EnemyData data)
    {
        var actor = MakeActor(data != null ? data.name : "Skeleton",
            data != null && data.sprite != null ? data.sprite : enemySprite,
            data != null && data.animatorController != null ? data.animatorController : enemyAnimator);
        actor.transform.SetParent(room.transform);
        actor.transform.position = room.Center(cell);
        var enemy = actor.AddComponent<Enemy>();
        enemy.Initialize(floor, data, cell);
        return enemy;
    }
    private void BeginFloor(bool restoreHealth)
    {
        combat.EndCombat();
        room.Generate(roomData, unchecked(seed + floor - 1), SpawnEnemy);
        movement.Initialize(room, combat, Vector2Int.zero);
        if (restoreHealth) player.RestoreHealth();
        Follow(true);
    }
    private void Update()
    {
        if (player == null) return;
        var k = Keyboard.current;
        if (k == null) return;
        if (k.rKey.wasPressedThisFrame && player.IsDead)
        {
            floor = 1;
            BeginFloor(true);
        }
        if (k.nKey.wasPressedThisFrame && !player.IsDead && !combat.IsFighting && room.EnemyCount == 0)
        {
            floor++;
            BeginFloor(false);
        }
    }
    private void LateUpdate() { if (player != null) Follow(false); }
    private void Follow(bool immediate)
    {
        Vector3 pos = player.transform.position;
        pos.z = transform.position.z;
        transform.position = immediate ? pos : Vector3.Lerp(transform.position, pos, 1f - Mathf.Exp(-12 * Time.deltaTime));
    }
    private void OnGUI()
    {
        if (player == null) return;
        GUILayout.BeginArea(new Rect(12, 12, 340, 175), GUI.skin.box);
        GUILayout.Label($"Floor {floor}  |  Enemies: {room.EnemyCount}");
        GUILayout.Label($"HP: {player.CurrentHealth:0.#} / {player.MaxHealth:0.#}");
        GUILayout.Label($"Damage: {player.GetStat("Damage"):0.#}  |  Defense: {player.GetStat("Defense"):0.#}");
        if (player.IsDead) GUILayout.Label("Defeated. Press R to restart.");
        else if (combat.IsFighting)
        {
            GUILayout.Label($"Enemy HP: {combat.Target.CurrentHealth:0.#} / {combat.Target.MaxHealth:0.#}");
            GUILayout.Label($"Last hits: {combat.LastPlayerDamage:0.#} / {combat.LastEnemyDamage:0.#}");
            GUILayout.Label("Automatic combat • F to flee");
        }
        else if (room.EnemyCount == 0) GUILayout.Label("Floor cleared! Press N for next floor.");
        else GUILayout.Label("WASD / arrows to move • bump an enemy to fight");
        GUILayout.EndArea();
    }
    private void OnDestroy() { if (spriteMaterial != null) Destroy(spriteMaterial); }
}
