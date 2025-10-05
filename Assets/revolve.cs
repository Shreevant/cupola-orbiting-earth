using UnityEngine;

public class SatelliteOrbit : MonoBehaviour
{
    public Transform target;          // The sphere (Earth)
    public float orbitSpeed = 20f;    // Speed of orbit
    public float distance = 10f;      // Orbit distance from the target

    public float angleX = 0f;
    public float angleY = 0f;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("No target assigned to SatelliteOrbit script!");
            enabled = false;
        }
    }

    void Update()
    {
        if (target == null) return;

        // Update orbit angles over time
        angleX += orbitSpeed * Time.deltaTime;      // Horizontal rotation
        angleY += orbitSpeed * 0.5f * Time.deltaTime; // Vertical tilt rotation

        // Convert spherical coordinates to cartesian
        float radX = Mathf.Deg2Rad * angleX;
        float radY = Mathf.Deg2Rad * angleY;

        float x = Mathf.Cos(radX) * Mathf.Cos(radY) * distance;
        float y = Mathf.Sin(radY) * distance;
        float z = Mathf.Sin(radX) * Mathf.Cos(radY) * distance;

        // Position the camera
        transform.position = target.position + new Vector3(x, y, z);

        // Always face the sphere
        transform.LookAt(target);
    }
}
