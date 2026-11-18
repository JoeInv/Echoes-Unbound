using UnityEngine;

[System.Serializable]
public class EchoLoadout
{
   public string name;
   public EchoBase prefab;
   public Sprite icon;
   public int echoId;
   public int fusionLvl;
   [System.NonSerialized] public int availableCount; 
}
