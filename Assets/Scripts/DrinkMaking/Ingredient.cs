using UnityEngine;

// Script for ingredients. Adds whichever ingredient is assigned to glass contents. 

public class Ingredient : MonoBehaviour
{
    public IngredientType ingredientType;
    public SpiritType spirit;
    public MixerType mixer;
    private DrinkStation station;


    public enum IngredientType
    {
        Spirit,
        Mixer,
        Ice
    }


    private void Awake()
    {
        station = GetComponentInParent<DrinkStation>();
    }


    public void AddToGlass()
    {
        if (station == null)
        {
            return;
        }

        if (!station.HasGlass())
        {
            return;
        }

        GlassContents glass = station.CurrentGlass.GetComponent<GlassContents>();

        if (glass == null)
        {
            return;
        }

        AddToGlass(glass);
    }


    public void AddToGlass(GlassContents glass)
    {
        if (glass == null)
        {
            return;
        }

        switch (ingredientType)
        {
            case IngredientType.Spirit:
            glass.AddSpirit(spirit, 1);
            break;

            case IngredientType.Mixer:
            glass.AddMixer(mixer, 1);
            break;

            case IngredientType.Ice:
            glass.AddIce(1);
            break;
        }
    }
}