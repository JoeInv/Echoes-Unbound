using UnityEngine;

//Used only for Sprig atm
//Allows echoes to see that Sprig is within range and if he is it applies the buff
public interface IBuffSource
{
    Transform transform { get; }
    float BuffRadius { get; }
    float BuffMultiplier { get; }

}
