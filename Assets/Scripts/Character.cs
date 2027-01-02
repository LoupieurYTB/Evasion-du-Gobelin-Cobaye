using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using ColorUtility = UnityEngine.ColorUtility;

public class Character : MonoBehaviour {
    [SerializeField] private float vitesseInitiale;
    [SerializeField] private float vitesse;
    [SerializeField] private float freinage;
    [SerializeField] private float puissanceSautInitiale;
    [SerializeField] private float puissanceSaut;
    [SerializeField] private float vitesseGrimpeInitiale;
    [SerializeField] private float vitesseGrimpe;
    [SerializeField] private float vieMax;
    [SerializeField] private float vie;
    [SerializeField] private Vector2 reaparition;
    [SerializeField] public float graviteInitiale;
    [SerializeField] private float vitesseColoration;

    public bool gagne = false;

    private Rigidbody2D body;

    private bool returned = false;

    private InputAction keyLeft;
    private InputAction keyRight;
    private InputAction keyJump;
    private InputAction keyClimb;
    private InputAction keyGrab;

    private Transform pointYeux;
    private float rayonDetectionYeux = 0.8f; // Taille de la zone vers les yeux
    private Transform pointBras;
    private float rayonDetectionBras = 0.3f; // Taille de la zone des bras (devant)
    private float rayonDetectionBras2 = 0.6f; // Taille de la zone des bras (devant et en bas)
    private Transform pointPieds;
    private float rayonDetectionPieds = 0.2f; // Taille de la zone sous les pieds
    private Transform pointTenirObjet;
    private LayerMask layerGround;
    private LayerMask layerCrate;
    private LayerMask layerExitDoor;

    private CameraFollow mainCamera;

    private GameObject key;
    public bool cleRecup = false;

    public GameObject crate = null;
    private Rigidbody2D crateRb;
    private Collider2D crateToTake;
    private Collider2D crateCl;

    private ExitDoor exitDoor;

    private Checkpoint checkpoint;
    public int checkpointNumero = 0;

    private bool touchingDanger = false;
    private bool touchingEnemy = false;
    private bool touchingAcid = false;

    private SpriteRenderer spriteRenderer;
    private Color couleurInitiale;
    private Color couleurAcide;

    //DoubleJumpPotion potion;
    private bool doubleJumpUnlocked = false;
    private bool doubleJumpUse = false;
    private float doubleJumpDuration = 0;
    private bool sautDemande = false; // Appui sur saut lu dans Update, utilise dans FixedUpdate

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        // Définition des valeurs d'objet
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        pointYeux = transform.Find("Eyes");
        pointBras = transform.Find("Arms");
        pointPieds = transform.Find("Feet");
        pointTenirObjet = transform.Find("Holding");
        layerGround = LayerMask.GetMask("Ground");
        layerCrate = LayerMask.GetMask("Crate");
        layerExitDoor = LayerMask.GetMask("Exit Door");
        mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CameraFollow>();
        key = GameObject.FindGameObjectWithTag("Key");
        exitDoor = GameObject.FindGameObjectWithTag("Finish").GetComponent<ExitDoor>();
        couleurInitiale = spriteRenderer.color;
        ColorUtility.TryParseHtmlString("#2F9147", out couleurAcide);

        // Stats initiales
        vitesse = vitesseInitiale;
        vitesseGrimpe = vitesseGrimpeInitiale;
        puissanceSaut = puissanceSautInitiale;
        vie = vieMax;
        graviteInitiale = body.gravityScale;

        // Inputs
        keyRight = InputSystem.actions.FindAction("Droite");
        keyLeft = InputSystem.actions.FindAction("Gauche");
        keyJump = InputSystem.actions.FindAction("Sauter");
        keyClimb = InputSystem.actions.FindAction("Grimper");
        keyGrab = InputSystem.actions.FindAction("Attraper");
    }

    // FixedUpdate is called once every fixed delay (0.02s), better for managing physics and collisions
    private void FixedUpdate() {
        // Faire déplacer et sauter le personnage
        if (!touchingAcid) deplacement(vitesse, puissanceSaut);
        else deplacement(vitesse * 0.15f, puissanceSaut * 0.15f);

        // Empêcher de double jump plusieurs fois après avoir déjà double jump
        if (isOnGround() && body.linearVelocity.y <= 0f){
            doubleJumpUse = false;
        }
    }

    // Update is called once per frame
    void Update() {
        // Memoriser l'appui sur saut pour ne pas le rater dans FixedUpdate
        if (keyJump.WasPressedThisFrame()) sautDemande = true;

        // Grimper
        if (keyClimb.IsPressed() && (keyLeft.IsPressed() || keyRight.IsPressed())) {
            grimper(vitesseGrimpe);
        }

        // Porter/Lâcher une caisse
        if (keyGrab.WasPressedThisFrame()) {
            if (crate == null) attraperCrate();
            else lacherCrate();
        }
        porterCrate();

        // Vérifier d'ouvrir la porte de sortie
        ouvrirExitDoor();

        // Actions après la détection du toucher
        if (touchingDanger) {
            degat(100,0,true);
        }
        if (touchingEnemy) {
            degat(33,10,true);
        }
        if (touchingAcid) {
            degat(15,0,false);
            spriteRenderer.color = Color.Lerp ( // Transition de couleur
                spriteRenderer.color, // De cette couleur
                couleurAcide, // À cette couleur
                vitesseColoration * Time.deltaTime // Dans cette durée
            );
        } else {
            spriteRenderer.color = Color.Lerp ( // Reset la couleur
                spriteRenderer.color,
                couleurInitiale,
                vitesseColoration * Time.deltaTime
            );
        }

        // Faire respawn quand le joueur meurt car il n'a plus de vie
        if (vie <= 0) {
            respawn(reaparition, vieMax);
        }

        // Timer des effets
        if (doubleJumpDuration > 0 && doubleJumpUnlocked) {
            doubleJumpDuration -= 1 * Time.deltaTime;
        } else {
            clearDoubleJumpEffect();
        }
        /// Faire pareil pour les autres effets à venir
    }

    private bool isOnGround() {
        return Physics2D.OverlapCircle(pointPieds.position, rayonDetectionPieds, layerGround) ||
            Physics2D.OverlapCircle(pointPieds.position, rayonDetectionPieds, layerCrate);
    }
    private bool isTouchingWall() {
        return Physics2D.OverlapCircle(pointBras.position, rayonDetectionBras, layerGround) ||
            Physics2D.OverlapCircle(pointBras.position, rayonDetectionBras, layerCrate);
    }

    // Détecter la collision
    private void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Danger")){
            touchingDanger = true;
        }
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.GetComponent<Circlewithspikes>() != null) {
            touchingEnemy = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Danger")){
            touchingDanger = false;
        }
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.GetComponent<Circlewithspikes>() != null){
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
        if (collider.gameObject.CompareTag("Finish") && cleRecup) {
            gagne = true;
            reaparition = new Vector2(-24.5f, -2.27f);
            respawn(reaparition, vieMax);
            mainCamera.teleport(-19.058f, -15.077f, -19.058f, mainCamera.transform.position.y);
        }
        if (collider.gameObject.CompareTag("Acid")) {
            touchingAcid = true;
        }
        if (collider.gameObject.CompareTag("DoubleJumpPotion")) {
            //potion = collider.GetComponent<DoubleJumpPotion>();
            //if (potion != null) {
                giveDoubleJumpEffect(5);
                //Destroy(potion.gameObject); // Détruire la potion après l'avoir ramassée
            //}
        }
    }

    private void OnTriggerExit2D(Collider2D collider) {
        if (collider.gameObject.CompareTag("Acid")){
            touchingAcid = false;
        }
    }

    private void ouvrirExitDoor() {
        if ((Physics2D.OverlapCircle(pointYeux.position, rayonDetectionYeux, layerExitDoor)) && cleRecup) {
            exitDoor.setSprite(exitDoor.openedSprite);
        } else {
            exitDoor.setSprite(exitDoor.closedSprite);
        }
    }

    private void attraperCrate() {
        crateToTake = Physics2D.OverlapCircle(pointBras.position, rayonDetectionBras2, layerCrate);
        if (crateToTake != null && crate == null) {
            crate = crateToTake.gameObject; // Prendre la crate

            crateRb = crate.GetComponent<Rigidbody2D>();
            crateRb.simulated = false; // Désactive la physique à la crate
            crateCl = crate.GetComponent<Collider2D>();
            crateCl.isTrigger = true; // Désactive les intéractiions de la crate
        }
    }
    private void porterCrate() {
        if (crate != null) {
            crate.transform.position = pointTenirObjet.position; // Téléporte la crate en permanence à l'endroit où le joueur tient des objets
            crate.transform.rotation = Quaternion.identity; // Empêcher la crate de tourner
        }
    }
    private void lacherCrate() {
        if (crate != null) {
            if (crateRb != null) {
                crateRb.simulated = true; // Re active la physique à la crate
                crateRb.linearVelocity = Vector2.zero;
                crateCl.isTrigger = false; // Re active les intéractiions de la crate
            }
            crate = null; // Reset la variable pour relâcher la crate
        }
    }

    private void degat(float valeur, float recul, bool infligeDuRecul) {
        if (valeur < vie) vie -= valeur * Time.deltaTime * valeur;
        else vie = 0;

        if (infligeDuRecul) {
            // Infliger du recul au personnage pour montrer qu'il prend des dégâts et pour éviter qu'il en subisse trop
            if (!returned) body.linearVelocity = new Vector2(-recul, body.linearVelocity.y);
            else body.linearVelocity = new Vector2(recul, body.linearVelocity.y);
            body.linearVelocity = new Vector2(body.linearVelocity.x, recul);
        }
    }

    private void respawn(Vector2 reaparition, float vieMax) {
        lacherCrate(); // Lâcher la crate à sa mort

        // Arrêter de bouger
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;

        // Se tp au dernier checkpoint ou au spawn
        transform.position = reaparition;

        // Arrêter de détecter le toucher des éléments
        touchingDanger = false;
        touchingEnemy = false;
        touchingAcid = false;

        regarderAdroite(); // Regarder à droite
        vie = vieMax; // Remettre la vie au maximum

        doubleJumpUnlocked = false; // Désactiver le double saut
        doubleJumpUse = false; // Réinitialiser l'utilisation du double saut
        doubleJumpDuration = 0;

        // Relâcher la clé et la remettre à sa position
        cleRecup = false;
        key.SetActive(true);
    }

    private void giveDoubleJumpEffect(float duration) {
        doubleJumpUnlocked = true;
        doubleJumpUse = false;
        doubleJumpDuration = duration;
    }
    private void clearDoubleJumpEffect() {
        doubleJumpUnlocked = false;
        doubleJumpUse = false;
        doubleJumpDuration = 0;
    }

    public void regarderAdroite() {
        returned = false;
        transform.eulerAngles = new Vector3(0f, 0f, 0f);
    }

    public void regarderAgauche() {
        returned = true;
        transform.eulerAngles = new Vector3(0f, 180f, 0f);
    }

    public void droite(float vitesse) {
        body.linearVelocity = new Vector2(vitesse, body.linearVelocity.y);
        regarderAdroite();
    }
    public void gauche(float vitesse) {
        body.linearVelocity = new Vector2(-vitesse, body.linearVelocity.y);
        regarderAgauche();
    }
    public void sauter(float puissance) {
        if (!touchingAcid) {
            if (isOnGround() && !touchingAcid) {
                body.linearVelocity = new Vector2(body.linearVelocity.x, puissance);
            }
        }
    }

    public void sauterDansLesAirs(float puissance) {
        if (!touchingAcid && !isOnGround() && doubleJumpUnlocked && !doubleJumpUse) {
            body.linearVelocity = new Vector2(body.linearVelocity.x, puissance);
            doubleJumpUse = true; // Marquer que le double saut a été utilisé
        }
    }
    
    public void grimper(float vitesseMonter) {
        if (isTouchingWall() && crate == null && !touchingAcid) body.linearVelocity = new Vector2(body.linearVelocity.x, vitesseMonter);
    }

    public void deplacement(float vitesse, float puissanceSaut) {
        if (keyRight.IsPressed() && !keyLeft.IsPressed()) droite(vitesse); // Aller à droite
        else if (keyLeft.IsPressed() && !keyRight.IsPressed()) gauche(vitesse); // Aller à gauche
        else { // Freiner
            float nouvelleVitesseX = Mathf.MoveTowards(body.linearVelocity.x, 0f, freinage * Time.deltaTime);
            body.linearVelocity = new Vector2(nouvelleVitesseX, body.linearVelocity.y);
        }
        if (keyJump.IsPressed()) sauter(puissanceSaut); // Sauter
        if (sautDemande) sauterDansLesAirs(puissanceSaut); // Faire un double jump
        sautDemande = false;
    }
}
