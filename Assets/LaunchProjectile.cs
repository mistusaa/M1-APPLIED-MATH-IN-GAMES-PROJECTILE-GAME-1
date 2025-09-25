using UnityEngine;
using UnityEngine.InputSystem; // new input system

public class LaunchProjectile : MonoBehaviour
{
    public Transform launchPoint;
    public GameObject projectile;
    public float launchVelocity = 10f;

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame) // example with spacebar
        {
            var _projectile = Instantiate(projectile, launchPoint.position, launchPoint.rotation);
            _projectile.GetComponent<Rigidbody>().linearVelocity = launchPoint.up * launchVelocity;
        }
    }
}
