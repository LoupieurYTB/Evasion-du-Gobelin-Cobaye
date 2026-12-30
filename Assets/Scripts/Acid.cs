using UnityEngine;

public class Acid : MonoBehaviour {
    [SerializeField] public float multiplicateurGravite;
    [SerializeField] public float vitesseChuteMax;

    Rigidbody2D rb;
    Character character;

    private void OnTriggerEnter2D(Collider2D other) {
        rb = other.attachedRigidbody;
        character = other.GetComponent<Character>();

        if (rb != null && other.gameObject.CompareTag("Player")) {
            // Limite la vitesse de chute
            if (rb.linearVelocity.y < -vitesseChuteMax) {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    -vitesseChuteMax
                );
            }

            // Réduit la gravité
            rb.gravityScale = character.graviteInitiale * multiplicateurGravite;
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        rb = other.attachedRigidbody;
        character = other.GetComponent<Character>();

        if (rb != null && other.gameObject.CompareTag("Player")) {
            // Rétablit la gravité normale
            rb.gravityScale = character.graviteInitiale;
        }
    }
}
