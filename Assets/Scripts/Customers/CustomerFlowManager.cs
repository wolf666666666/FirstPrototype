using UnityEngine;

// Script for managing flow of events for customers. Enter -> Dialogue -> Recieve order -> Dialogue -> Leave -> Next customer.

public class CustomerFlowManager : MonoBehaviour
{
    public static CustomerFlowManager Instance;

    public CustomerOrderManager orderManager;
    public WinScreen winScreen;

    public float nextCustomerDelay = 1.5f;

    private void Awake()
    {
        Instance = this;
    }

    public void CustomerArrived()
    {
        Customer customer = orderManager.currentCustomer;

        if (customer == null)
        {
            Debug.LogWarning("There is no current customer.");
            return;
        }

        orderManager.GiveCurrentOrder();

        customer.dialogueTrigger.inkJSON = customer.preOrderDialogue;

        customer.dialogueTrigger.ShowVisualCue();
    }

    public void CustomerDrinkServed()
    {
        Customer customer = orderManager.currentCustomer;

        if (customer == null)
        { 
            Debug.LogWarning("There is no current customer.");
            return;
        }

        DialogueManager.GetInstance().EnterDialogueMode(customer.postOrderDialogue,
        
            () =>
            {
                if (customer.dialogueAnimator != null)
                {
                    customer.dialogueAnimator.StopTalking();
                }

                CustomerDialogueFinished();
            },

            () =>
            {
                if (customer.dialogueAnimator != null)
                {
                    customer.dialogueAnimator.StartTalking();
                }
            }
        );
    }

    public void CustomerDialogueFinished()
    {
        Customer customer = orderManager.currentCustomer;

        if (customer == null)
        {
            Debug.LogWarning("There is no current customer.");
            return;
        }

        customer.movementManager.WalkOut();    
    }

    public void CustomerLeft()
    {
        if (orderManager.IsLastCustomer())
        {
            Debug.Log("FINAL CUSTOMER HAS LEFT. DAY COMPLETE!");

            winScreen.ShowWinScreen();
            return;
        }

        orderManager.MoveToNextCustomer();

        orderManager.currentCustomer.movementManager.WalkIn();
    }

    private void StartNextCustomer()
    {
        Customer customer = orderManager.currentCustomer;

        if (customer == null)
        {
            Debug.LogWarning("Cannot start next customer. No current customer.");
            return;
        }

        customer.movementManager.WalkIn();
    }
}