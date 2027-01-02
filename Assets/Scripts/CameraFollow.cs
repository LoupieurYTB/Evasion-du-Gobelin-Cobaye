using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour {
    [SerializeField] private Transform toFollow;
    [SerializeField] private float decalageX;
    [SerializeField] private float vitesse;
    [SerializeField] public float limiteMinX;
    [SerializeField] public float limiteMaxX;
    private Vector3 positionCible;

    private InputAction keyLeft;
    private InputAction keyRight;

    private float direction = 1; // 1 = droite | -1 = gauche

    void Start() { // Start is called once before the first execution of Update after the MonoBehaviour is created
        keyRight = InputSystem.actions.FindAction("Droite");
        keyLeft = InputSystem.actions.FindAction("Gauche");
    }

    void Update() { // Update is called once per frame
        if (keyRight.IsPressed() && !keyLeft.IsPressed()) {
            direction = 1;
        } else if (keyLeft.IsPressed() && !keyRight.IsPressed()) {
            direction = -1;
        } else {
            direction = 0;
        }
    }

    // LateUpdate is called once after Update, useful for elements that follows another one
    void LateUpdate() {
        if (toFollow == null) return;

        positionCible = new Vector3(
            toFollow.position.x + decalageX * direction,
            transform.position.y,
            transform.position.z
        );

        // Limites de la caméra (pour ne pas aller trop à gauche ou trop à droite
        positionCible.x = Mathf.Clamp(positionCible.x, limiteMinX, limiteMaxX);

        // Déplacement fluide de la caméra
        transform.position = Vector3.Lerp(transform.position, positionCible, vitesse * Time.deltaTime);
    }

    public void teleport(float _limiteMinX, float _limiteMaxX, float positionX, float positionY) {
        limiteMinX = _limiteMinX;
        limiteMaxX = _limiteMaxX;
        transform.position = new Vector3(positionX, positionY, transform.position.z);
    }
}
