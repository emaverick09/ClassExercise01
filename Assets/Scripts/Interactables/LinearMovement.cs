using UnityEngine;

public class LinearMovement : MonoBehaviour
{
    public Transform initialTransform;
    public Transform endTransform;

    private Vector3 movingTarget;

    public float speed = 1.0f;

    private float distanceLimit = 0.1f;

    private bool movingForward = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (initialTransform != null)
        {
            transform.position = initialTransform.position;
            movingForward = true;
            movingTarget = endTransform.position;
        }


    }

    // Update is called once per frame
    void Update()
    {
        Vector3 dir = (movingTarget - transform.position).normalized;

        transform.Translate(dir * speed * Time.deltaTime);


        if (Vector3.Distance(transform.position, movingTarget) < distanceLimit)
        {
            if (movingForward == true)
            {
                movingForward = false;
                movingTarget = initialTransform.position;
            }
            else
            {
                movingForward = true;
                movingTarget = endTransform.position;
            }
        }
    }
}
