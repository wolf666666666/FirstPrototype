using System.Collections.Generic;
using UnityEngine;

public enum GlassType
{
    None,
    Martini,
    Hurricane,
    Tumbler,
    Margarita,
    HiBall,
    Shot
}

public enum SpiritType
{
    None,
    Whiskey,
    Tequila,
    Jager,
    Vodka,
    Gin,
    Rum
}

public enum MixerType
{
    None,
    Cola,
    Lemonade
}

[CreateAssetMenu(fileName = "New Drink", menuName = "Bartending/Drink Recipe")]
public class DrinkRecipe : ScriptableObject
{
    public string drinkName;
    public GlassType glass;

    public List<SpiritAmount> spirits = new List<SpiritAmount>();
    public List<MixerAmount> mixers = new List<MixerAmount>();

    public int iceUnits;
}
