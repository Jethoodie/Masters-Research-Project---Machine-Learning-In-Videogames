using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class Combo
{
    //This will store combo fundamentals including the success values, the combo itself,
    //if it's offence or not, along with some easy to access stamina and dmg counts.
    public int Index;
    //This will be true for offensive, false for defensive.
    public bool isOffence;
    public List<string> comboStr;
    public float successVal;
    public int runCount;
    public int stamCost;
    public int maxDmg;
}
