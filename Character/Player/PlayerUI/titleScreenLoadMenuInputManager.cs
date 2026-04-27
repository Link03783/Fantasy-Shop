using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

//public class titleScreenLoadMenuInputManager : MonoBehaviour
//{
    //PlayerControls playerControls;

    //[Header("Title Screen Inputs")]
    //[SerializeField] bool deleteCharacterSlot = false;

    //private void Update()
    //{
     //   if (deleteCharacterSlot)
     //   {
     //       deleteCharacterSlot = false;
     //       TitleScreenManager.instance.AttemptToDeleteCharacterSlot();
     //   }
    //}

    //private void OnEnable()
    //{
     //   if(playerControls == null) { playerControls = new PlayerControls(); }
    //    playerControls.Enable();
    //}
    //private void OnDisable()
   // {
    //    playerControls.Disable();
    //}
    //}


public class UIMatchScrollWheelToSelectedButton : MonoBehaviour
{
    [SerializeField] private GameObject previousSelected;
    [SerializeField] private RectTransform contentPanel;
    [SerializeField] private ScrollRect scrollRect;

    private GameObject currentSelected;
    private RectTransform currentSelectedTransform;

    private void Update()
    {
        currentSelected = EventSystem.current.currentSelectedGameObject;

        if (currentSelected != previousSelected)
        {
            previousSelected = currentSelected;

            if (currentSelected != null)
            {
                currentSelectedTransform = currentSelected.GetComponent<RectTransform>();
                SnapTo(currentSelectedTransform);
            }
        }

        // NEW: Mouse scroll wheel support (only when hovering viewport)
        HandleScrollWheel();
    }

    private void HandleScrollWheel()
    {
        RectTransform viewport = scrollRect.viewport ?? scrollRect.GetComponent<RectTransform>();
        if (viewport == null) return;

        // Get the Canvas (ScrollRect doesn't have a direct 'canvas' property)
        Canvas canvas = scrollRect.GetComponentInParent<Canvas>();
        Camera cam = null;
        if (canvas != null)
        {
            // Screen Space - Overlay: null cam
            // Screen Space - Camera / World Space: use worldCamera
            if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                cam = canvas.worldCamera;
            }
        }

        // Check if mouse is over the viewport
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, Input.mousePosition, cam, out localPoint))
        {
            if (viewport.rect.Contains(localPoint))
            {
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                if (scroll != 0f)
                {
                    Canvas.ForceUpdateCanvases();
                    // Negative sign: wheel forward (positive) scrolls content down (decrease normalizedPosition)
                    // Multiply by 2-5 for sensitivity (tweak as needed per wheel notch)
                    scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                        scrollRect.verticalNormalizedPosition + scroll * 1f
                    );
                }
            }
        }
    }

    private void SnapTo(RectTransform target)
    {
        Canvas.ForceUpdateCanvases();
        Vector2 newPosition = scrollRect.transform.InverseTransformPoint(contentPanel.position) -
                              scrollRect.transform.InverseTransformPoint(target.position);
        // Lock X-axis (horizontal) to 0, only scroll Y (vertical)
        newPosition.x = 0f;
        contentPanel.anchoredPosition = newPosition;
    }
}

