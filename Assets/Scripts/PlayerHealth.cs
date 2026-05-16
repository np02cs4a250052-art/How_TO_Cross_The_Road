using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("=== Settings ===")]
    public float knockbackForce  = 10f;
    public float dieAfterSeconds = 3f;

    private bool isDead = false;
    private Rigidbody rb;
    private Animator animator;

    void Start()
    {
        rb       = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Car") && !isDead)
        {
            Die(collision);
        }
    }

    void Die(Collision collision)
    {
        isDead = true;
        Debug.Log("[Player] HIT BY CAR - DEAD!");

        // Trigger death animation
        if (animator != null)
            animator.SetBool("isDead", true);

        // Knockback
        if (rb != null)
        {
            rb.isKinematic = false;
            Vector3 hitDirection = -collision.contacts[0].normal;
            hitDirection.y = 0.5f;
            rb.AddForce(hitDirection * knockbackForce, ForceMode.Impulse);
        }

        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(dieAfterSeconds);
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}