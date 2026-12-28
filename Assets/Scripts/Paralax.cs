using UnityEngine;
using UnityEngine.UIElements;

public class Paralax : MonoBehaviour {
    [SerializeField] private float decalage;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Vector3 positionInitiale;
    [SerializeField] private Vector3 positionInitialeCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        //positionInitiale = transform.position;
        //positionInitialeCamera = cameraTransform.position;
    }

    // LateUpdate is called once per frame but after Update
    void LateUpdate() {
        Vector3 deplacementCamera = cameraTransform.position - positionInitialeCamera;
        transform.position = positionInitiale + deplacementCamera * decalage;
    }
}
