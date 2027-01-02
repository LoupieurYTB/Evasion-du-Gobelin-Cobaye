using UnityEngine;
using UnityEngine.InputSystem;

public class MouseParalax : MonoBehaviour {
    [SerializeField] private float decalage;
    [SerializeField] public Vector3 positionInitiale;
    [SerializeField] private float vitesseDecalage;

    private Vector3 positionCibleDecalage;

    private Vector2 positionSouris;
    private Vector2 centreEcran;

    // LateUpdate is called once per frame but after Update
    void LateUpdate() {
        if (Mouse.current == null) return;

        positionSouris = Mouse.current.position.ReadValue();

        centreEcran = new Vector2(
            Screen.width / 2f,
            Screen.height / 2f
        );

        //Vector2 direction = (positionSouris - centreEcran).normalized;
        Vector2 direction = new Vector2(
            (positionSouris.x - centreEcran.x) / centreEcran.x,
            (positionSouris.y - centreEcran.y) / centreEcran.y
        );
        direction = Vector2.ClampMagnitude(direction, 1f);

        positionCibleDecalage = positionInitiale + (Vector3)direction * decalage;

        // Déplacement fluide du décalage
        transform.localPosition = Vector3.Lerp(transform.localPosition, positionCibleDecalage, vitesseDecalage * Time.deltaTime);
    }
}
