using UnityEngine;
using UnityEngine.UIElements;

public class Checkpoint : MonoBehaviour {
    [SerializeField] public Vector2 checkpoint;
    [SerializeField] public int numero = 0;

    private Rigidbody2D body;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        body = GetComponent<Rigidbody2D>();
        checkpoint = body.position;
    }

    // Update is called once per frame
    void Update() {
        
    }
}
