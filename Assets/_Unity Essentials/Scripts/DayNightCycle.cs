using UnityEngine;

public class DayNightCycle : MonoBehaviour {
    [Tooltip("Number of real-time seconds for a full day cycle (360 degrees).")]
    public float secondsPerDay = 60f;

    void Update() {
        float rotationSpeed = 360f / secondsPerDay;
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}
