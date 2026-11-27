
using UnityEngine;

public class SodaGun : DraggableObject
{
    [Header("Soda Gun Settings")]
    public Transform snapPoint;

    private Glass currentGlass;
    private Glass attachedGlass;

    public bool InPosition { get; private set; }

    protected override void Update()
    {
        base.Update();

        if (attachedGlass != null && HandManager.Instance.heldObject == attachedGlass.transform)
        {
            ReturnGunToStart();
        }
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);

        Glass glass = collision.GetComponentInParent<Glass>();

        if (glass != null)
        {
            currentGlass = glass;
        }
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);

        Glass glass = collision.GetComponentInParent<Glass>();

        if (glass != null && glass == currentGlass)
        {
            currentGlass = null;
        }
    }

    protected override void OnPickedUp()
    {
        InPosition = false;
        attachedGlass = null;

        transform.SetParent(originalParent);
    }

    protected override void OnDropped()
    {
        if (currentGlass != null && snapPoint != null)
        {
            transform.position = snapPoint.position;
            transform.SetParent(currentGlass.transform);

            attachedGlass = currentGlass;
            InPosition = true;
        }
        else
        {
            ReturnGunToStart();
        }
    }

    private void ReturnGunToStart()
    {
        InPosition = false;
        attachedGlass = null;
        currentGlass = null;

        transform.SetParent(originalParent);
        transform.position = objectStart.transform.position;
    }
}
