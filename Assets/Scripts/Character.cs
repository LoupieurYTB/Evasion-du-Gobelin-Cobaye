using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour {
    [SerializeField] private float vitesse;
    [SerializeField] private float freinage;
    [SerializeField] private float saut;
    [SerializeField] private float vitesseGrimpe;
    [SerializeField] private float vieMax;
    [SerializeField] public float vie;
    [SerializeField] private Vector2 reaparition;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;

    private InputAction keyLeft;
    private InputAction keyRight;
    private InputAction keyJump;
    private InputAction keyClimb;
    private InputAction keyGrab;

    //private float multiplicateurChute = 2.5f; // Plus le chiffre est haut, plus il accélère vite
    //private float vitesseChuteMax = -20f; // Limite pour éviter de tomber trop vite

    private Transform pointPieds;
    private float rayonDetectionPieds = 0.2f; // Taille de la zone sous les pieds
    private Transform pointCorps;
    private float rayonDetectionCorps = 0.4f; // Taille de la zone du corps
    private Transform pointYeux;
    private float rayonDetectionYeux = 0.8f; // Taille de la zone vers les yeux
    private LayerMask layerGround;
    private LayerMask layerCrate;

    private GameObject key;
    public bool cleRecup = false;

    public GameObject crate;

    private Checkpoint checkpoint;
    public int checkpointNumero = 0;

    private bool touchingDanger = false;
    private bool touchingEnemy = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        pointPieds = transform.Find("Feet");
        pointCorps = transform.Find("Body");
        pointYeux = transform.Find("Eyes");
        layerGround = LayerMask.GetMask("Ground");
        layerCrate = LayerMask.GetMask("Crate");
        key = GameObject.FindGameObjectWithTag("Key");
        vie = vieMax;

        keyRight = InputSystem.actions.FindAction("Droite");
        keyLeft = InputSystem.actions.FindAction("Gauche");
        keyJump = InputSystem.actions.FindAction("Sauter");
        keyClimb = InputSystem.actions.FindAction("Grimper");
        keyGrab = InputSystem.actions.FindAction("Attraper");
    }

    // Is called when the script is loaded
    private void Awake() {
    }

    // Update is called once per frame
    void Update() {
        deplacement(vitesse, saut);
        //gererChute();
        if (toAwall() && keyClimb.IsPressed() && (keyLeft.IsPressed() || keyRight.IsPressed())) {
            grimper(vitesseGrimpe);
        }
        if (lookAcrate() && keyGrab.WasPressedThisFrame()) {
            Debug.Log("Prendre une boîte");
        }

        if (touchingDanger) {
            degat(100,0);
        }
        if (touchingEnemy) {
            degat(33,10);
        }
        
        // Régénération
        /*if (!touchingDanger && !touchingEnemy && vie < vieMax) vie += 5 * Time.deltaTime;
        else if (vie > vieMax) vie = vieMax;*/

        if (vie <= 0) {
            respawn(reaparition, vieMax);
        }
    }

    /*private void gererChute() {
        if (body.linearVelocity.y < 0) {
            body.linearVelocity += Vector2.up * Physics2D.gravity.y * (multiplicateurChute - 1) * Time.deltaTime;

            if (body.linearVelocity.y < vitesseChuteMax) {
                body.linearVelocity = new Vector2(body.linearVelocity.x, vitesseChuteMax);
            }
        }
    }*/

    // Détecter si les pieds touchent le sol
    private bool isOnGround() {
        return Physics2D.OverlapCircle(pointPieds.position, rayonDetectionPieds, layerGround) ||
            Physics2D.OverlapCircle(pointPieds.position, rayonDetectionPieds, layerCrate);
    }
    private bool toAwall() {
        return Physics2D.OverlapCircle(pointCorps.position, rayonDetectionCorps, layerGround) ||
            Physics2D.OverlapCircle(pointCorps.position, rayonDetectionCorps, layerCrate);
    }
    private bool lookAcrate() {
        //crate = // récupérer cette crate qu'on regarde pour le stocker dans la variable, pour ensuite pouvoir téléporter cette crate en permanence devant le joueur par rapport à cette variable, puis reset la variable quand on reappuie sur la touche pour grab pour relâcher la caisse
        return Physics2D.OverlapCircle(pointYeux.position, rayonDetectionYeux, layerCrate);
    }

    // Détecter la collision
    private void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Danger")){
            touchingDanger = true;
        }
        if (collision.gameObject.CompareTag("Enemy")) {
            touchingEnemy = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Danger")){
            touchingDanger = false;
        }
        if (collision.gameObject.CompareTag("Enemy")){
            touchingEnemy = false;
        }
    }

    // Détecter le toucher
    private void OnTriggerEnter2D(Collider2D collider){
        if (collider.gameObject.CompareTag("Key")){
            collider.gameObject.SetActive(false); // Cacher la clé qu'on a récupérée
            cleRecup = true; // Dire qu'on a récupéré la clé
        }
        if (collider.gameObject.CompareTag("Checkpoint")){
            checkpoint = collider.GetComponent<Checkpoint>(); // Récupérer les valeurs dans le script de Checkpoint
            if (checkpointNumero < checkpoint.numero) {
                reaparition = checkpoint.checkpoint;
                checkpointNumero = checkpoint.numero;
            }
        }
    }

    /*private void OnTriggerExit2D(Collider2D collider) {

    }*/

    private void degat(float valeur, float recul) {
        if (valeur < vie) {
            vie -= valeur * Time.deltaTime * valeur;

            // Infliger du recul au personnage pour montrer qu'il prend des dégâts et pour éviter qu'il en subisse trop
            if (!spriteRenderer.flipX) body.linearVelocity = new Vector2(-recul, body.linearVelocity.y);
            else body.linearVelocity = new Vector2(recul, body.linearVelocity.y);
            body.linearVelocity = new Vector2(body.linearVelocity.x, recul);
        }
        else vie = 0;
    }

    private void respawn(Vector2 reaparition, float vieMax) {
        transform.position = reaparition;
        touchingDanger = false;
        touchingEnemy = false;
        vie = vieMax;
        cleRecup = false;
        key.SetActive(true);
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

    public void grimper(float vitesseMonter) {
        body.linearVelocity = new Vector2(body.linearVelocity.x, vitesseMonter);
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
