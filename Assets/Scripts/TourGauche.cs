using UnityEngine;

public class TourGauche : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawn;

    public Vector2 GetDirection()
    {
        return Vector2.left;
    }

    public void Tirer()
    {
        GameObject balle = Instantiate(
            bulletPrefab,
            bulletSpawn.position,
            Quaternion.identity
        );

        balle.GetComponent<Bullet>().SetDirection(GetDirection());
    }
}
