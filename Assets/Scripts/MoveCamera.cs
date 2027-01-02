using Unity.VisualScripting;
using UnityEngine;

public class MoveCamera : MonoBehaviour {
    [SerializeField] private float vitesse;
    [SerializeField] private Vector3 destination;
    private Vector3 initialPosition;

    private bool toDestination = false;

    void Start() {
        initialPosition = transform.position;
    }

    /*MoveCamera() {
        Events.Controls.AddListener(goToDestination);
        Events.Menu.AddListener(goToInitialPosition);
    }*/
    void OnEnable() {
        Events.Controls.AddListener(goToDestination);
        Events.Menu.AddListener(goToInitialPosition);
    }

    void OnDisable() {
        Events.Controls.RemoveListener(goToDestination);
        Events.Menu.RemoveListener(goToInitialPosition);
    }
    
    private void goToDestination() {
        toDestination = true;
    }

    private void goToInitialPosition() {
        toDestination = false;
    }

    void Update() {
        if (toDestination) {
            transform.position = Vector3.Lerp(transform.position, destination, vitesse * Time.deltaTime);
        } else {
            transform.position = Vector3.Lerp(transform.position, initialPosition, vitesse * Time.deltaTime);
        }
    }
}
