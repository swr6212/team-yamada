
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WeaponDrag : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("武器設定")]
    public string weaponName = "武器";

    [Min(1)]
    public int weaponID = 1;

    // CSVから枠数を取得するため、現在は使用しない
    public int materiaSlotCount = 3;

    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private RectTransform dragImage;
    private bool isDragging;

    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        if (canvas == null)
        {
            Debug.LogError("WeaponDrag：Canvasが見つかりません。");
            enabled = false;
            return;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("武器ドラッグ開始：" + weaponName);

        if (weaponID < 1)
        {
            Debug.LogWarning("武器IDが無効です。");
            return;
        }

        Image source = GetComponent<Image>();

        if (source == null || source.sprite == null)
        {
            Debug.LogWarning("武器画像のSpriteがありません。");
            return;
        }

        GameObject copy = new GameObject(
            "Dragging_" + weaponName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        copy.transform.SetParent(canvas.transform, false);
        copy.transform.SetAsLastSibling();

        Image image = copy.GetComponent<Image>();
        image.sprite = source.sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;

        dragImage = copy.GetComponent<RectTransform>();
        dragImage.sizeDelta =
            GetComponent<RectTransform>().rect.size;

        canvasGroup.blocksRaycasts = false;
        isDragging = true;

        MoveDragImage(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || dragImage == null)
            return;

        MoveDragImage(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log(
            "武器ドラッグ終了。ドロップ先："
            + (eventData.pointerCurrentRaycast.gameObject != null
                ? eventData.pointerCurrentRaycast.gameObject.name
                : "なし")
        );

        if (dragImage != null)
        {
            Destroy(dragImage.gameObject);
        }

        dragImage = null;

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        isDragging = false;
    }

    private void MoveDragImage(PointerEventData eventData)
    {
        RectTransform canvasRect =
            canvas.transform as RectTransform;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint))
        {
            dragImage.localPosition = localPoint;
        }
    }
}
