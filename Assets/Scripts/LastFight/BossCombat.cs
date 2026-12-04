
using UnityEngine;

public class BossCombat : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] firePoints;
    [SerializeField] private GameObject laserPrefab;
    [SerializeField] private float fireRate = 2f;

    private float nextFireTime;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    private void Update()
    {
        if (player == null) return;

        AimAtPlayer();

        if (Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    private void AimAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                5f * Time.deltaTime
            );
        }
    }

    private void Fire()
    {
        foreach (Transform firePoint in firePoints)
        {
            Instantiate(
                laserPrefab,
                firePoint.position,
                firePoint.rotation
            );
        }
    }
}
