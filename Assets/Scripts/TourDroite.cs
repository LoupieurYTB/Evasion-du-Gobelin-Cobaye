using UnityEngine;

public class TourDroite : MonoBehaviour {
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawn;

    GameObject balle;

    public void Tirer() {
        balle = Instantiate(
            bulletPrefab,
            bulletSpawn.position,
            Quaternion.identity
        );

        balle.GetComponent<Bullet>().SetDirection(Vector2.right);
    }
}