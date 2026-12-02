using UnityEngine;

/// <summary>
/// Player movement (WASD / Arrow keys) and jumping (Space) using a CharacterController.
/// Touching a Hazard or falling into a gap = game over.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpHeight = 1.6f;
    public float gravity = -25f;
    public float turnSpeed = 12f;

    [Header("Fail")]
    public float fallLimit = -8f;

    CharacterController cc;
    float verticalVelocity;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        Renderer r = GetComponentInChildren<Renderer>();
        if (r != null)
        {
            Material m = new Material(r.sharedMaterial);
            m.color = new Color(0.15f, 0.45f, 1f);
            r.material = m;
        }
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.State != GameState.Playing) return;

        Vector2 input = GameInput.Move();
        Vector3 move = new Vector3(input.x, 0f, input.y);
        if (move.sqrMagnitude > 1f) move.Normalize();

        // Jump + gravity
        if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (cc.isGrounded && GameInput.JumpPressed())
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * moveSpeed + Vector3.up * verticalVelocity;
        cc.Move(velocity * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f)
            transform.forward = Vector3.Lerp(transform.forward, move, turnSpeed * Time.deltaTime);

        // Fell into a gap
        if (transform.position.y < fallLimit && gm != null)
            gm.Lose("You fell into a gap!");
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.GetComponent<Hazard>() != null && GameManager.Instance != null)
            GameManager.Instance.Lose("You crashed into an obstacle!");
    }
}
