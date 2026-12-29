using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Cardinal grid snapping, last-pressed direction priority and smooth movement
// adapted from the donor. The generated grid is the collision authority.
[RequireComponent(typeof(Player))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveDuration = 0.12f;
    private Player player;
    private RoomGenerator room;
    private Combat combat;
    private Animator anim;
    private Vector2Int lastPressed, facing = Vector2Int.down;
    private Coroutine move;
    public Vector2Int Cell { get; private set; }
    public bool IsMoving => move != null;

    public void Initialize(RoomGenerator generator, Combat encounter, Vector2Int cell)
    {
        player = GetComponent<Player>();
        anim = GetComponent<Animator>();
        room = generator;
        combat = encounter;
        Teleport(cell);
    }
    public void Teleport(Vector2Int cell)
    {
        if (move != null) StopCoroutine(move);
        move = null;
        Cell = cell;
        transform.position = room.Center(cell);
        Idle();
    }
    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null || room == null || player.IsDead || combat.IsFighting) return;
        if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame) lastPressed = Vector2Int.up;
        if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame) lastPressed = Vector2Int.down;
        if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame) lastPressed = Vector2Int.left;
        if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame) lastPressed = Vector2Int.right;
        if (move != null) return;
        var dir = Held(keyboard, lastPressed) ? lastPressed : Vector2Int.zero;
        if (dir == Vector2Int.zero)
            foreach (var option in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                if (Held(keyboard, option)) { dir = option; break; }
        if (dir == Vector2Int.zero) return;
        TryStep(dir);
    }
    private static bool Held(Keyboard k, Vector2Int dir) =>
        dir == Vector2Int.up ? k.wKey.isPressed || k.upArrowKey.isPressed :
        dir == Vector2Int.down ? k.sKey.isPressed || k.downArrowKey.isPressed :
        dir == Vector2Int.left ? k.aKey.isPressed || k.leftArrowKey.isPressed :
        dir == Vector2Int.right && (k.dKey.isPressed || k.rightArrowKey.isPressed);
    public bool TryStep(Vector2Int direction)
    {
        if (room == null || move != null || player.IsDead || combat.IsFighting ||
            Mathf.Abs(direction.x) + Mathf.Abs(direction.y) != 1) return false;
        facing = direction;
        var target = Cell + direction;
        if (!room.IsWalkable(target)) { Idle(); return false; }
        var enemy = room.EnemyAt(target);
        if (enemy != null) { combat.StartCombat(enemy); return false; }
        move = StartCoroutine(Move(target));
        return true;
    }
    private IEnumerator Move(Vector2Int target)
    {
        Play("Walk" + DirectionName());
        var start = transform.position;
        var end = room.Center(target);
        float duration = Mathf.Max(0.01f, moveDuration / Mathf.Max(0.1f, player.GetStat("Move Speed")));
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            transform.position = Vector3.Lerp(start, end, elapsed / duration);
            yield return null;
        }
        transform.position = end;
        Cell = target;
        move = null;
        Idle();
    }
    private string DirectionName() => facing == Vector2Int.up ? "Up" : facing == Vector2Int.left ? "Left" : facing == Vector2Int.right ? "Right" : "Down";
    public void Idle() => Play("Idle" + DirectionName());
    public void Play(string state)
    {
        if (anim != null && anim.runtimeAnimatorController != null && anim.HasState(0, Animator.StringToHash(state)))
            anim.Play(state, 0, 0f);
    }
}
