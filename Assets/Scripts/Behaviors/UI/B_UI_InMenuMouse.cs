using UnityEngine;
using UnityEngine.InputSystem;

public class B_UI_InMenuMouse : MonoBehaviour
{
    // cached RectTransform for this UI element
    RectTransform _rectTransform;
    // nearest parent canvas
    Canvas _parentCanvas;
    // Optional bounds RectTransform: this object's on-screen position will be clamped inside this RectTransform when provided.
    [SerializeField] RectTransform boundsRectTransform;
    // Optional padding (in canvas local units / pixels) to keep some space between this element and the bounds edges.
    [SerializeField] Vector2 boundsPadding = Vector2.zero;

    void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        // Prefer finding the Canvas by tag "Canvas" so scenes that place the Canvas at root are handled.
        var canvasGO = GameObject.FindWithTag("Canvas");
        if (canvasGO != null)
            _parentCanvas = canvasGO.GetComponent<Canvas>();
        else
            _parentCanvas = GetComponentInParent<Canvas>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePositionToMouse();
    }

    // Moves this UI element so its position on the canvas matches the current mouse position.
    // Uses the new Input System (Mouse.current). Falls back to legacy Input.mousePosition if needed.
    void UpdatePositionToMouse()
    {
        if (_rectTransform == null)
            _rectTransform = GetComponent<RectTransform>();

        if (_rectTransform == null)
            return; // not a UI element

        // Read mouse screen position using new input system when available
        Vector2 screenPos;
        if (Mouse.current != null)
        {
            screenPos = Mouse.current.position.ReadValue();
        }
        else
        {
            screenPos = Input.mousePosition;
        }

        // Ensure we have a parent canvas reference
        if (_parentCanvas == null)
        {
            var canvasGO = GameObject.FindWithTag("Canvas");
            if (canvasGO != null)
                _parentCanvas = canvasGO.GetComponent<Canvas>();
            else
                _parentCanvas = GetComponentInParent<Canvas>();
        }

    if (_parentCanvas != null && _parentCanvas.renderMode != RenderMode.WorldSpace)
        {
            // For Screen Space Overlay or Screen Space Camera canvases convert screen point to local point
            var canvasRect = _parentCanvas.GetComponent<RectTransform>();
            Camera cam = _parentCanvas.renderMode == RenderMode.ScreenSpaceCamera ? _parentCanvas.worldCamera : null;

            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, cam, out localPoint))
            {
                // If a bounds RectTransform is provided, clamp the localPoint so the element remains inside its rect.
                // Determine effective bounds: explicit `boundsRectTransform` if provided, otherwise use parent RectTransform.
                RectTransform effectiveBounds = boundsRectTransform != null ? boundsRectTransform : (_rectTransform.parent as RectTransform) ?? _rectTransform;

                if (effectiveBounds != null)
                {
                    // Get world corners of the bounds rect, convert to canvas local space
                    Vector3[] worldCorners = new Vector3[4];
                    effectiveBounds.GetWorldCorners(worldCorners);
                    Vector2[] localCorners = new Vector2[4];
                    for (int i = 0; i < 4; i++)
                        localCorners[i] = canvasRect.InverseTransformPoint(worldCorners[i]);

                    // compute min and max in canvas local space
                    Vector2 min = localCorners[0];
                    Vector2 max = localCorners[2];

                    // element size in canvas local units: account for lossyScale so size matches canvas space
                    Vector2 elemSize = Vector2.Scale(_rectTransform.rect.size, _rectTransform.lossyScale);
                    Vector2 pivot = _rectTransform.pivot;

                    // offsets to keep the element fully inside the bounds based on pivot
                    Vector2 minOffset = new Vector2(elemSize.x * pivot.x, elemSize.y * pivot.y) + boundsPadding;
                    Vector2 maxOffset = new Vector2(elemSize.x * (1f - pivot.x), elemSize.y * (1f - pivot.y)) + boundsPadding;

                    float minX = min.x + minOffset.x;
                    float maxX = max.x - maxOffset.x;
                    float minY = min.y + minOffset.y;
                    float maxY = max.y - maxOffset.y;

                    // Clamp localPoint
                    localPoint.x = Mathf.Clamp(localPoint.x, minX, maxX);
                    localPoint.y = Mathf.Clamp(localPoint.y, minY, maxY);
                }

                // Set localPosition so the element aligns with the mouse. Keep current z.
                _rectTransform.localPosition = new Vector3(localPoint.x, localPoint.y, _rectTransform.localPosition.z);
            }
            else
            {
                // Fallback: failed to convert screen->canvas local point. Place using screen coordinates
                // (should be fine for ScreenSpace-Overlay). Keep z.
                _rectTransform.position = new Vector3(screenPos.x, screenPos.y, _rectTransform.position.z);
            }
        }
        else
        {
            // World space canvas or no canvas: convert screen to world point using main camera
            Camera cam = Camera.main;
            if (cam != null)
            {
                // Keep the same Z distance from camera as current position
                float z = cam.WorldToScreenPoint(_rectTransform.position).z;
                Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, z));
                _rectTransform.position = worldPos;
            }
            else
            {
                // As a last resort, place in screen-space coordinates (may not be correct for world canvases)
                _rectTransform.position = new Vector3(screenPos.x, screenPos.y, _rectTransform.position.z);
            }
        }
    }
}
