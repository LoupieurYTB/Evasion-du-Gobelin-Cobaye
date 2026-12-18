using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour {
    [SerializeField] private float vitesse;
    [SerializeField] private float freinage;
    [SerializeField] private float saut;
    [SerializeField] private float pv;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;

    private InputAction keyLeft;
    private InputAction keyRight;
    private InputAction keyJump;

    private float multiplicateurChute = 2.5f; // Plus le chiffre est haut, plus il accélère vite
    private float vitesseChuteMax = -20f; // Limite pour éviter de tomber trop vite

    private Transform pointPieds;
    private float rayonDetection = 0.2f; // Taille de la zone sous les pieds
    private LayerMask layerFloor;

    private bool collisionDetected = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        pointPieds = transform.Find("GroundCheck");
        layerFloor = LayerMask.GetMask("Floor");

        keyRight = InputSystem.actions.FindAction("Droite");
        keyLeft = InputSystem.actions.FindAction("Gauche");
        keyJump = InputSystem.actions.FindAction("Sauter");
    }

    // Is called when the script is loaded
    private void Awake() {
    }

    // Update is called once per frame
    void Update() {
        deplacement(vitesse, saut);
        gererChute();

        Debug.Log("PV : " + pv);
    }

    private void gererChute() {
        if (body.linearVelocity.y < 0) {
            body.linearVelocity += Vector2.up * Physics2D.gravity.y * (multiplicateurChute - 1) * Time.deltaTime;

            if (body.linearVelocity.y < vitesseChuteMax) {
                body.linearVelocity = new Vector2(body.linearVelocity.x, vitesseChuteMax);
            }
        }
    }

    // Détecter si les pieds touchent le sol
    private bool isOnGround() {
        return Physics2D.OverlapCircle(pointPieds.position, rayonDetection, layerFloor);
    }

    // Détecter la collision avec le niveau
    private void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Level")){
            collisionDetected = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Level")){
            collisionDetected = false;
        }
    }

    public void droite(float vitesse) {
        //transform.Translate(Vector2.right * Time.deltaTime * vitesse);
        body.linearVelocity = new Vector2(vitesse, body.linearVelocity.y);
        spriteRenderer.flipX = false; // Regarder à droite
    }
    public void gauche(float vitesse) {
        //transform.Translate(Vector2.left * Time.deltaTime * vitesse);
        body.linearVelocity = new Vector2(-vitesse, body.linearVelocity.y);
        spriteRenderer.flipX = true; // Regarder à gauche
    }
    public void sauter(float puissance) {
        //transform.Translate(Vector2.up * Time.deltaTime * saut);
        if (isOnGround()) body.linearVelocity = new Vector2(body.linearVelocity.x, puissance);
    }

    public void deplacement(float vitesse, float saut) {
        //bool keyRight = (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed);
        //bool keyLeft = (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed);
        //bool keyJump = (Keyboard.current.upArrowKey.isPressed || Keyboard.current.spaceKey.isPressed || Keyboard.current.wKey.isPressed);

        if (keyRight.IsPressed() && !keyLeft.IsPressed()) droite(vitesse);
        else if (keyLeft.IsPressed() && !keyRight.IsPressed()) gauche(vitesse);
        else {
            // Freiner
            float nouvelleVitesseX = Mathf.MoveTowards(body.linearVelocity.x, 0f, freinage * Time.deltaTime);
            body.linearVelocity = new Vector2(nouvelleVitesseX, body.linearVelocity.y);
        }
        if (keyJump.IsPressed()) sauter(saut);
    }
}
