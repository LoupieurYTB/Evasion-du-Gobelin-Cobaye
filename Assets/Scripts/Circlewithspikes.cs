using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Circlewithspikes : MonoBehaviour
{
    [SerializeField] private float vitesse = 2f;
    [SerializeField] private float distance = 5f;

    private Rigidbody2D body;
    private float limiteGauche;
    private float limiteDroite;
    private int direction = 1;

    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
        limiteGauche = body.position.x;
        limiteDroite = limiteGauche + distance;
    }

    private void FixedUpdate()
    {
        if (body.position.x >= limiteDroite)
        {
            direction = -1;
        }
        else if (body.position.x <= limiteGauche)
        {
            direction = 1;
        }

        body.linearVelocity = new Vector2(direction * vitesse, body.linearVelocity.y);
    }
}
