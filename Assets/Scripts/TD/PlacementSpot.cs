using System.Collections.Generic;
using UnityEngine;

public class PlacementSpot : MonoBehaviour
{
  public static readonly List<PlacementSpot> allSpots = new List<PlacementSpot>();
  [SerializeField] private GameObject marker;
  public bool IsOccupied { get; private set; }
  private void OnEnable()
  {
    allSpots.Add(this);
  }
  private void OnDisable()
  {
    allSpots.Remove(this);
  }
  public void MarkOccupied()
  {
    IsOccupied = true;
  }

  private void Awake()
  {
    marker.SetActive(false);
  }

  public void ShowMarker(bool visible)
  {
    marker.SetActive(visible && !IsOccupied);
  }
}
