using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour {
    [SerializeField] private Transform character;
    [SerializeField] private float decalageX;
    [SerializeField] private float vitesse;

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

    void LateUpdate() { // Called once per frame executed after Update
        if (character == null) return;

        Vector3 positionCible = new Vector3(
            character.position.x + decalageX * direction,
            transform.position.y,
            transform.position.z
        );

        // Déplacement fluide de la caméra
        transform.position = Vector3.Lerp(transform.position, positionCible, vitesse * Time.deltaTime);
    }
}
