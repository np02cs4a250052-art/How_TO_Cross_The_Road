using System.Collections;
using UnityEngine;

public class CarAI : MonoBehaviour
{
    [Header("=== Car Settings ===")]
    public float moveSpeed     = 5f;
    public float rotationSpeed = 5f;

    [Header("=== Traffic Light ===")]
    public TrafficLightController trafficLight;
    public Transform stopLine; // Empty GameObject placed AT the stop line
    public float stopZoneRadius = 10f; // How far from stop line the car obeys light

    [Header("=== Waypoints ===")]
    public Transform[] waypoints;
    public float waypointRadius = 0.5f;

    private int currentWaypoint = 0;

    private Transform wheelFL;
    private Transform wheelFR;
    private Transform wheelRL;
    private Transform wheelRR;

    void Start()
    {
        wheelFL = FindChild("Car_13_Wheel_Front_Left");
        wheelFR = FindChild("Car_13_Wheel_Front_Right");
        wheelRL = FindChild("Car_13_Wheel_Rear_Left");
        wheelRR = FindChild("Car_13_Wheel_Rear_Right");

        if (trafficLight == null)
           trafficLight = Object.FindFirstObjectByType<TrafficLightController>();
    }

    void Update()
    {
        if (waypoints.Length == 0) return;

        bool shouldStop = ShouldStop();

        if (!shouldStop)
            MoveToWaypoint();

        SpinWheels(!shouldStop);
    }

    bool ShouldStop()
    {
        if (trafficLight == null) return false;
        if (stopLine == null) return false;

        // Check if light is red or yellow
        bool isRedOrYellow =
            trafficLight.CurrentState == TrafficLightController.LightState.Red ||
            trafficLight.CurrentState == TrafficLightController.LightState.Yellow;

        if (!isRedOrYellow) return false;

        // Get distance from car to stop line
        float distToStopLine = Vector3.Distance(
            transform.position,
            stopLine.position);

        // Check if car is APPROACHING (not yet crossed)
        // Using dot product to check if stop line is in front of car
        Vector3 toStopLine = stopLine.position - transform.position;
        float dot = Vector3.Dot(transform.forward, toStopLine.normalized);
        bool isApproaching = dot > 0; // positive = stop line is ahead

        // Only stop if within zone AND stop line is still ahead
        return distToStopLine <= stopZoneRadius && isApproaching;
    }

    void MoveToWaypoint()
    {
        Transform target = waypoints[currentWaypoint];
        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.deltaTime);
        }

        transform.position += transform.forward * moveSpeed * Time.deltaTime;

        float dist = Vector3.Distance(transform.position, target.position);
        if (dist < waypointRadius)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        }
    }

    void SpinWheels(bool isMoving)
    {
        float spinSpeed = isMoving ? moveSpeed * 100f * Time.deltaTime : 0f;
        if (wheelFL) wheelFL.Rotate(spinSpeed, 0, 0);
        if (wheelFR) wheelFR.Rotate(spinSpeed, 0, 0);
        if (wheelRL) wheelRL.Rotate(spinSpeed, 0, 0);
        if (wheelRR) wheelRR.Rotate(spinSpeed, 0, 0);
    }

    Transform FindChild(string childName)
    {
        Transform child = transform.Find(childName);
        if (child == null)
            Debug.LogWarning($"[CarAI] Could not find '{childName}'");
        return child;
    }
}