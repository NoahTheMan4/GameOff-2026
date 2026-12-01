using UnityEngine;

public class Boing : MonoBehaviour
{
    public float BoingForce = 10f;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = other.gameObject.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                float direction = Mathf.Sign(other.transform.position.x - transform.position.x);

                playerRb.linearVelocity = new Vector2(0f, playerRb.linearVelocity.y);

                playerRb.AddForce(new Vector2(direction * BoingForce, 0f), ForceMode2D.Impulse);
            }
        }
    }
}