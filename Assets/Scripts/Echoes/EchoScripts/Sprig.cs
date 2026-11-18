using System.Collections.Generic;
using UnityEngine;

public class Sprig : EchoBase, IBuffSource
{
    protected override string attackDesc => "Buffs the damage of nearby echoes";
    public override string echoName => "Sprig"; // Name of the Sprig echo
    protected override int echoId => 11; // Unique echo ID for Sprig
    [SerializeField] private float buffMultiplier = 1.5f; // Damage multiplier for nearby echoes
    [SerializeField] private GameObject buffEffectPrefab; // Visual effect prefab for the buff


    public float BuffRadius => range;
    public float BuffMultiplier => buffMultiplier;
    private readonly Dictionary<EchoBase, GameObject> activeBuffEffects = new Dictionary<EchoBase, GameObject>();
    protected override void Update()
    {
        //Drops the buff effects from echoes that are no longer in range/no longer exist
        var toRemove = new List<EchoBase>();
        foreach (var pair in activeBuffEffects)
        {
            bool stillInRange = pair.Key != null && (pair.Key.transform.position - transform.position).sqrMagnitude <= BuffRadius * BuffRadius;
            if (!stillInRange)
            {
                if (pair.Value != null)
                {
                    Destroy(pair.Value); // Remove the visual effect
                }
                toRemove.Add(pair.Key);
            }
        }
        foreach (EchoBase echo in toRemove) activeBuffEffects.Remove(echo);
        
        //Adds the buff effect to echoes in range that don't have one yet
            foreach(EchoBase echo in ActiveEchoes)
            {
                if (echo == this || echo == null || activeBuffEffects.ContainsKey(echo)) continue;
                float distance = (echo.transform.position - transform.position).sqrMagnitude;
                if (distance <= BuffRadius * BuffRadius)
                {
                    GameObject effect = Instantiate(buffEffectPrefab, echo.transform.position, Quaternion.identity, echo.transform);
                    effect.transform.localPosition = new Vector3(-0.1f, 0.1f, 0f); 
                    activeBuffEffects[echo] = effect;
                }
            }
        }
    
    protected override void OnDisable()
    {
        base.OnDisable();
        foreach (var effect in activeBuffEffects.Values)
        {
            if (effect != null)
            {
                Destroy(effect); // Clean up visual effects when Sprig is disabled
            }
        }
         activeBuffEffects.Clear();
    }
}
