using UnityEngine;

// Script for draggable ingredients. Can be picked up with mouse, adds its ingredient when dragged to glass, returns ingredient to start when dropped elsewhere.

public class BottleIngredient : DraggableObject
{
    private Ingredient ingredient;
    private Glass currentGlass;

    protected override void Awake()
    {
        base.Awake();

        ingredient = GetComponent<Ingredient>();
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

    protected override void OnDropped()
    {
        if (currentGlass != null)
        {
            GlassContents contents = currentGlass.GetComponent<GlassContents>();

            if (contents != null && ingredient != null)
            {
                ingredient.AddToGlass(contents);
                Debug.Log("Ingredient added to " + currentGlass.name);
            }
        }

        base.OnDropped();

        currentGlass = null;
    }
}
