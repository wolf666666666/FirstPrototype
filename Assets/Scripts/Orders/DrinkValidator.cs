using UnityEngine;

public class DrinkValidator : MonoBehaviour
{
    public bool Validate(GlassContents glass, DrinkRecipe recipe)
    {
        if (glass == null || recipe == null)
        {
            return false;
        }

        if (glass.glassType != recipe.glass)
        {
            Debug.Log("Wrong glass.");
            return false;
        }

        if (glass.spirits.Count != recipe.spirits.Count)
        {
            Debug.Log("Incorrect number of spirit types.");
            return false;
        }
        foreach (SpiritAmount requiredSpirit in recipe.spirits)
        {
            SpiritAmount actualSpirit = glass.spirits.Find(x => x.spirit == requiredSpirit.spirit);

            if (actualSpirit == null || actualSpirit.units != requiredSpirit.units)
            {
                Debug.Log("Incorrect spirit or spirit quantity: " + requiredSpirit.spirit);
                return false;
            }
        }

        if (glass.mixers.Count != recipe.mixers.Count)
        {
            Debug.Log("Incorrect number of mixer types.");
            return false;
        }
        foreach (MixerAmount requiredMixer in recipe.mixers)
        {
            MixerAmount actualMixer = glass.mixers.Find(x => x.mixer == requiredMixer.mixer);

            if (actualMixer == null || actualMixer.units != requiredMixer.units)
            {
                Debug.Log("Incorrect mixer or mixer quantity: " + requiredMixer.mixer);
                return false;
            }
        }

        if (glass.iceUnits != recipe.iceUnits)
        {
            Debug.Log("Incorrect amount of ice.");
            return false;
        }

        Debug.Log("Drink is correct!");

        return true;
    }
}
