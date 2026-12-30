using UnityEngine;
using UnityEngine.InputSystem;

public class MouseParalax : MonoBehaviour {
    [SerializeField] private float decalage;
    [SerializeField] private Vector3 positionInitiale;
    [SerializeField] private float vitesseDecalage;

    private Vector3 positionCibleDecalage;

    private Vector2 positionSouris;
    private Vector2 centreEcran;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        //positionInitiale = transform.position;
    }

    // LateUpdate is called once per frame but after Update
    void LateUpdate() {
        positionSouris = Mouse.current.position.ReadValue();

        centreEcran = new Vector2(
            Screen.width / 2f,
            Screen.height / 2f
        );

        Vector2 direction = (positionSouris - centreEcran).normalized;

        positionCibleDecalage = positionInitiale + (Vector3)direction * decalage;

        // Déplacement fluide du décalage
        transform.position = Vector3.Lerp(transform.position, positionCibleDecalage, vitesseDecalage * Time.deltaTime);
    }
}
