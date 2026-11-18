using UnityEngine;

//Lets SelectionIndicator treat echoes and enemies the same way when tapping on them to select them
public interface IsSelectable
{
  Transform transform { get; }
  void SetSelectionIndicator(bool isSelected);  
} 