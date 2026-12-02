using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


//This script is for the cooldown visual on the buttons and making them interactable
//Originally wasn't going to be its own script, but having it on its own allows me to use it for other things down the line.
public class ButtonAvailbility : MonoBehaviour
{
    private Image image;
    private Button button;
    private Image cooldownOverlay;
    private Color inactiveColor = Color.grey;
    private Color activeColor = Color.white;
        
    private void Awake()
    {
        image = GetComponent<Image>();
        button = GetComponent<Button>();
        cooldownOverlay = CreateOverlay();
    }

    //Creates the overlay visual for the button cooldown
    private Image CreateOverlay()
    {
        GameObject overlayObj = new GameObject("CooldownOverlay", typeof(RectTransform));
        overlayObj.transform.SetParent(transform, false);

        RectTransform rt = overlayObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image overlayImage = overlayObj.AddComponent<Image>();
        overlayImage.sprite = image.sprite;
        overlayImage.color = new Color(0f, 0f, 0f, 0.6f);
        overlayImage.type = Image.Type.Filled;
        overlayImage.fillMethod = Image.FillMethod.Radial360;
        overlayImage.fillOrigin = (int)Image.Origin360.Top;
        overlayImage.fillClockwise = true;
        overlayImage.raycastTarget = false;

        return overlayImage;
    }

    //Tracks the cooldown progress, starting at 0 when used and going up to 1 when its ready to be used again
    public void SetProgress(float progress)
    {
        if (image != null)
        {
            image.color = Color.Lerp(inactiveColor, activeColor, progress);
        }
        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = 1f-progress;
        }
        if (button != null)
        {
            button.interactable = progress >= 1f;
        }
    }

    public void SetSelected(bool selected)
    {
        if (image != null)
        {
            image.color = selected ? inactiveColor : activeColor;
        }
        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = 0f;
        }
        if (button != null)
        {
            button.interactable = true;
        }
    }

}
