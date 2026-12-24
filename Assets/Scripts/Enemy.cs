using UnityEngine;

public class Enemy : MonoBehaviour {
    [SerializeField] private float vitesse;
    [SerializeField] private double maxCooldownMouvement;

    private double cooldownMouvement = 0;

    private Rigidbody2D body;

    public bool returned = false;

    private Transform pointYeux;
    private float rayonDetectionYeux = 0.55f; // Taille de la zone vers les yeux
    private LayerMask layerGround;
    private LayerMask layerCrate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        body = GetComponent<Rigidbody2D>();
        pointYeux = transform.Find("Eyes");
        layerGround = LayerMask.GetMask("Ground");
        layerCrate = LayerMask.GetMask("Crate");
    }

    // Update is called once per frame
    void Update() {
        if (cooldownMouvement <= 0) {
            if (!returned) {
                droite(vitesse);
            } else {
                gauche(vitesse);
            }
        }
        if (isLookingObstacles() && cooldownMouvement <= 0) {
            cooldownMouvement = maxCooldownMouvement;
            seRetourner();
        } else if (isLookingCrate()) {
            cooldownMouvement = maxCooldownMouvement;
        }

        if (cooldownMouvement > 0)
        {
            cooldownMouvement -= 1 * Time.deltaTime;
        }
        else if (cooldownMouvement < 0)
        {
            cooldownMouvement = 0;
        }
    }

    private bool isLookingObstacles() {
        return Physics2D.OverlapCircle(pointYeux.position, rayonDetectionYeux, layerGround) ||
            Physics2D.OverlapCircle(pointYeux.position, rayonDetectionYeux, layerCrate);
    }
    private bool isLookingCrate() {
        return Physics2D.OverlapCircle(pointYeux.position, rayonDetectionYeux, layerCrate);
    }

    public void regarderAdroite() {
        returned = false;
        transform.eulerAngles = new Vector3(0f, 0f, 0f);
    }

    public void regarderAgauche() {
        returned = true;
        transform.eulerAngles = new Vector3(0f, 180f, 0f);
    }

    public void seRetourner() {
        if (!returned) {
            regarderAgauche();
        } else {
            regarderAdroite();
        }
    }

    public void droite(float vitesse) {
        body.linearVelocity = new Vector2(vitesse, body.linearVelocity.y);
        regarderAdroite();
    }
    public void gauche(float vitesse) {
        body.linearVelocity = new Vector2(-vitesse, body.linearVelocity.y);
        regarderAgauche();
    }
}
