using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EchoCatalog", menuName = "Echoes/Echo Catalog")]

//Holds the list of all echoes for other scripts to use without having to re-enter every echo
public class EchoCatalog : ScriptableObject
{
    public List<EchoEntry> entries;
    public EchoEntry FindById(int echoId) => entries.Find(e => e.prefab.EchoId == echoId);
}
