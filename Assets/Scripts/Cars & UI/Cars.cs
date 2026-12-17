using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cars : MonoBehaviour
{
    public float speed = 14f;
    public GameObject headLights;

    // For randomisation filling
    [HideInInspector] public int color; // 0 = 1st car, 1 = 2nd car
    [HideInInspector] public Vector2Int cell; // Check where car is on grid
    [HideInInspector] public GameObject box; // The box that hides the car type

    //A list of place that it can drive to
    private List<Vector3> points = new List<Vector3>();

    public bool IsMoving()
    {
        return points.Count > 0;
    }

    public void Drive(List<Vector3> path)
    {
        points = path;
    }

    public void ChangeSlot(Vector3 slot)
    {
        if (IsMoving())
        {
            points[points.Count - 1] = slot; // still driving
        }
        else
        {
            points.Add(slot); //parked, so add new slot
        }
    }

    private void Update()
    {
        if (!IsMoving())
        {
            return;
        }
        Vector3 target = points[0];
        target.y = transform.position.y; // lock so cant drive in Y axis

        //Look at the next point, finish going in, face the camera
        if(points.Count > 1)
        {
            transform.LookAt(target);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        //Arrive to new position, time to remove and create a new goal
        if(transform.position == target)
        {
            points.RemoveAt(0);
        }
    }
}
