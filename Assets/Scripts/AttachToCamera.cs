using UnityEngine;
using UnityEngine.InputSystem;

public class AttachToCamera : MonoBehaviour {
    [SerializeField] private Transform attachedCamera;
    private Vector3 positionCible;

    private Vector3 decalage;

    void Start() {
        if (attachedCamera == null) return;

        decalage = transform.position - attachedCamera.position;
    }

    void LateUpdate() {
        if (attachedCamera == null) return;

        transform.position = attachedCamera.position + decalage;
    }
}
