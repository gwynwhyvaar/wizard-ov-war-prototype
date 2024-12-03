using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    [SerializeField] private GameObject _projectilePrefab, _secondaryProjectilePrefab;
    [SerializeField] private Transform _primaryPojectileSpawnPoint, _secondaryPojectileSpawnPoint;
    [SerializeField] private AudioClip _shootAudioClip;
    [SerializeField] private float _fireRate, _secondaryFireRate;

    private float _primaryLastTimeFired, _secondaryLastTimeFired;

    // Update is called once per frame
    private void FixedUpdate()
    {
        FirePrimaryWeapon();
        FireSecondaryWeapon();
    }

    private void FirePrimaryWeapon()
    {
        if (gameObject == null) return;
        if (Input.GetMouseButton(0) && Time.time >= _primaryLastTimeFired + 1 / _fireRate)
        {
            Instantiate(_projectilePrefab, _primaryPojectileSpawnPoint.position, transform.rotation);
            _primaryLastTimeFired = Time.time;
        }
    }

    private void FireSecondaryWeapon()
    {
        if (gameObject == null) return;
        if (Input.GetKeyDown(KeyCode.LeftShift) && Time.time >= _secondaryLastTimeFired + 1 / _secondaryFireRate)
        {
            Instantiate(_secondaryProjectilePrefab, _secondaryPojectileSpawnPoint.position, transform.rotation);
            _secondaryLastTimeFired = Time.time;
        }
    }
}