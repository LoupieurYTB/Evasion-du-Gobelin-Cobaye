using UnityEngine;

public class Paralax : MonoBehaviour {
    [SerializeField] private float decalage;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Vector3 positionInitiale;
    [SerializeField] private Vector3 positionInitialeCamera;

    // LateUpdate is called once per frame but after Update
    void LateUpdate() {
        Vector3 deplacementCamera = cameraTransform.position - positionInitialeCamera;
        transform.position = positionInitiale + deplacementCamera * decalage;
    }
}
