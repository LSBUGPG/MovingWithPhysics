using UnityEngine;

public class Movement : MonoBehaviour
{
    public float force = 5f;
    [SerializeField] private Rigidbody physics;
    private bool jump;
    private bool onGround;

    private void Update()
    {
        jump = jump || Input.GetButtonDown("Jump");
    }

    private void FixedUpdate()
    {
        if (jump && onGround)
        {
            physics.AddForce(Vector3.up * force, ForceMode.Impulse);
            jump = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            onGround = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            onGround = false;
        }
    }
}
