using UnityEngine;

//Used by the Shielder Robot and lets an enemy check if it is inside an active shield 
public interface IShieldSource
{
    Transform transform { get; }
    float ShieldRadius { get; }
    bool IsShieldActive { get; }
}
