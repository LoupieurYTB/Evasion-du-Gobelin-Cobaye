using UnityEngine;
public class Bullet : MonoBehaviour
{
    public float vitesse = 10f;
    public float lifeTime = 1f;
    private Vector2 direction;

    public void SetDirection(Vector2 direction)
    {
        this.direction = direction.normalized;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(direction * vitesse * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Tour") return;
        Destroy(gameObject);
    }
}
