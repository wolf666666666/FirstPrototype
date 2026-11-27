using UnityEngine;

// Script for managing customer physical movement. Responsible for controlling movement of individual character (not reallty a manager).

public class CustomerMovementManager : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float walkSpeedTwo = 1f;
    public float scaleSpeed = 0.025f;

    public Transform doorPosition;
    public Transform leavePosition;
    public Transform finalPosition;

    public CustomerFlowManager customerFlowManager;
    public DoorController doorController;

    public Vector3 finalScale = new Vector3(0.075f, 0.075f, 0f);

    public Animator animator;

    public SpriteRenderer sprite;
    public int sortingOrder = 0;

    private bool walkingIn;
    private bool walkingOut;
    private bool scaling;

    private void Update()
    {
        if (walkingIn)
        {
            WalkTowards(doorPosition);

            if (HasReached(doorPosition))
            {
                walkingIn = false;
                sprite.sortingOrder = 4;
                scaling = true;

                animator.SetBool("IsWalking", false);
                animator.SetBool("IsScaling", true);

                if (doorController != null)
                {
                    doorController.OpenDoors();
                }
            }
        }

        if (scaling)
        {
            transform.localScale = Vector3.MoveTowards(transform.localScale,finalScale,scaleSpeed * Time.deltaTime);

            transform.position = Vector3.MoveTowards(transform.position,finalPosition.position,walkSpeedTwo * Time.deltaTime);

            bool reachedScale = Vector3.Distance(transform.localScale, finalScale) < 0.001f;
            bool reachedPosition = Vector3.Distance(transform.position, finalPosition.position) < 0.01f;

            if (reachedScale && reachedPosition)
            {
                transform.localScale = finalScale;
                transform.position = finalPosition.position;

                scaling = false;

                animator.SetBool("IsScaling", false);

                CustomerArrived();
            }
        }

        if (walkingOut)
        {
            WalkTowards(leavePosition);

            if (HasReached(leavePosition))
            {
                walkingOut = false;

                CustomerLeft();
            }
        }
    }

    private void WalkTowards(Transform target)
    {
        transform.position = Vector3.MoveTowards(transform.position,target.position,walkSpeed * Time.deltaTime);
    }

    private bool HasReached(Transform target)
    {
        return Vector3.Distance(transform.position, target.position) < 0.01f;
    }

    public void WalkIn()
    {
        sprite.sortingOrder = 2;
        walkingIn = true;
        walkingOut = false;
        scaling = false;

        animator.SetBool("IsWalking", true);
        animator.SetBool("IsScaling", false);
    }

    public void WalkOut()
    {
        walkingIn = false;
        scaling = false;
        walkingOut = true;

        animator.SetBool("IsWalking", true);
    }

    private void CustomerArrived()
    {
        if (customerFlowManager != null)
        {
            customerFlowManager.CustomerArrived();
        }
    }

    private void CustomerLeft()
    {
        if (customerFlowManager != null)
        {
            customerFlowManager.CustomerLeft();
        }
    }
}