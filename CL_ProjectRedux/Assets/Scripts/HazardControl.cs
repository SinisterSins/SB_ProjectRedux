using UnityEngine;

public class HazardControl : MonoBehaviour
{
    Vector2 startPosition;
    public float speed;
    Rigidbody2D hazardBody;

    public bool bounce;

    public Transform moveToObj;
    Vector3 targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        hazardBody = GetComponent<Rigidbody2D>();

        targetPosition = moveToObj.position;
    }

    // Update is called once per frame
    void Update()
    {
        //move to a target position
        Vector2 newPosition = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.fixedDeltaTime);
        hazardBody.MovePosition(newPosition);

        //if we nearly reached the target position
        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            //if this hazard is supposed to bounce
            if (bounce)
            {
                BounceBack();
            }
            else
            {
                RestartPosition();
            }
        }
    }

    void BounceBack()
    {
        //if we were moving to the target object
        if(targetPosition == moveToObj.position)
        {
            //change to move to start position
            targetPosition = startPosition;
        }
        else
        {
            //if not, move to target object
            targetPosition = moveToObj.position;
        }
    }

    void RestartPosition()
    {
        //go back to start position
        transform.position = startPosition;
    }
}
