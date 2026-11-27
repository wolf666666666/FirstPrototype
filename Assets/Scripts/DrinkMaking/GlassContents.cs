using System.Collections.Generic;
using UnityEngine;

// Script for glass contents. Keeps track of glass type, allows ingredients and ice to be added to glass and keeps track of current units, sets maximum capacity based on glass type. 


[System.Serializable]
public class SpiritAmount
{
    public SpiritType spirit;
    public int units;
}

[System.Serializable]
public class MixerAmount
{
    public MixerType mixer;
    public int units;
}


public class GlassContents : MonoBehaviour
{
    public static GlassContents Instance;
    public GlassType glassType;

    public List<SpiritAmount> spirits = new List<SpiritAmount>();
    public List<MixerAmount> mixers = new List<MixerAmount>();

    public int currentUnits = 0;
    public int iceUnits = 0;

    public int MaxCapacity
    {
        get
        {
            switch (glassType)
            {
                case GlassType.Hurricane:
                case GlassType.HiBall:
                return 8;

                case GlassType.Martini:
                case GlassType.Margarita:
                case GlassType.Tumbler:
                return 4;

                case GlassType.Shot:
                return 2;

                default:
                return 0;
            }
        }
    }

    public bool IsFull()
    {
        return currentUnits >= MaxCapacity;
    }

    public bool CanAddUnits(int units)
    {
        return currentUnits + units <= MaxCapacity;
    }

    public void AddSpirit(SpiritType spirit, int units)
    {
        if (!CanAddUnits(units))
        {
            Debug.Log("Glass is full!");
            return;
        }

        SpiritAmount existingSpirit = spirits.Find(x => x.spirit == spirit);

        if (existingSpirit != null)
        {
            existingSpirit.units += units;
        }
        else
        {
            spirits.Add(new SpiritAmount { spirit = spirit, units = units });
        }

        currentUnits += units;

        Debug.Log("Added " + units + " units of " + spirit);
        Debug.Log("Glass: " + currentUnits + "/" + MaxCapacity);
    }

    public void AddMixer(MixerType mixer, int units)
    {
        if (!CanAddUnits(units))
        {
            Debug.Log("Glass is full!");
            return;
        }

        MixerAmount existingMixer = mixers.Find(x => x.mixer == mixer);

        if (existingMixer != null)
        {
            existingMixer.units += units;
        }
        else
        {
            mixers.Add(new MixerAmount { mixer = mixer, units = units });
        }

        currentUnits += units;

        Debug.Log("Added " + units + " units of " + mixer);
        Debug.Log("Glass: " + currentUnits + "/" + MaxCapacity);
    }

    public void AddIce(int units)
    {
        if (!CanAddUnits(units))
        {
            Debug.Log("Glass is full. Cannot add ice.");
            return;
        }

        iceUnits += units;
        currentUnits += units;

        Debug.Log("Added " + units + " unit(s) of ice.");
    }

    public void EmptyGlass()
    {
        spirits.Clear();
        mixers.Clear();

        iceUnits = 0;
        currentUnits = 0;

        Debug.Log("Glass emptied");
    }
}