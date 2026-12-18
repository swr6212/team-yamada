
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(Image))]
public class GridMateriaItem : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerClickHandler
{
    [Header("マテリアID")]
    [SerializeField, Min(1)]
    private int wordsID = 1;

    public int WordsID => wordsID;
    public bool WasPlaced => wasPlaced;

    [Header("マテリアの形状")]
    [SerializeField]
    private List<Vector2Int> shape = new List<Vector2Int>()
    {
        new Vector2Int(0, 0),
        new Vector2Int(1, 0),
        new Vector2Int(0, 1)
    };

    [Header("マテリアの見た目")]
    [SerializeField] private Color materiaColor = Color.cyan;

    private WandGridManager gridManager;
    private RectTransform rectTransform;
    private RectTransform canvasRect;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Image rootImage;

    // 在庫の元の位置
    private Transform inventoryParent;
    private Vector2 inventoryPosition;
    private Vector2 inventorySizeDelta;
    private int inventorySiblingIndex;
    private Vector2 inventoryAnchorMin;
    private Vector2 inventoryAnchorMax;
    private Vector2 inventoryPivot;

    // ドラッグ開始時の情報
    private Transform originalParent;
    private Vector2 originalPosition;
    private Vector2 originalSizeDelta;
    private Vector2 originalAnchorMin;
    private Vector2 originalAnchorMax;
    private Vector2 originalPivot;

    private Vector2 dragOffset;

    private bool wasPlaced;
    private Vector2Int originalCell;
    private bool isDragging;

    private static GridMateriaItem currentDraggingItem;

    public IReadOnlyList<Vector2Int> Shape => shape;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        rootImage = GetComponent<Image>();

        gridManager = FindFirstObjectByType<WandGridManager>();
        canvas = GetComponentInParent<Canvas>();

        if (canvas != null)
            canvasRect = canvas.transform as RectTransform;

        // 在庫の元の位置を保存
        inventoryParent = transform.parent;
        inventoryPosition = rectTransform.anchoredPosition;
        inventorySizeDelta = rectTransform.sizeDelta;
        inventorySiblingIndex = transform.GetSiblingIndex();
        inventoryAnchorMin = rectTransform.anchorMin;
        inventoryAnchorMax = rectTransform.anchorMax;
        inventoryPivot = rectTransform.pivot;

        rootImage.color = new Color(1f, 1f, 1f, 0.001f);
        rootImage.raycastTarget = true;

        if (shape == null || shape.Count == 0)
            shape = new List<Vector2Int> { Vector2Int.zero };

        NormalizeShape();
        RefreshShapeVisuals();

        if (wordsID < 1)
        {
            Debug.LogError(
                "GridMateriaItem：Words IDが設定されていません。" + name
            );
        }
    }

    // ドラッグ開始
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (gridManager == null)
            gridManager = FindFirstObjectByType<WandGridManager>();

        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();

        if (canvas != null)
            canvasRect = canvas.transform as RectTransform;

        if (gridManager == null || canvasRect == null)
        {
            Debug.LogError(
                "GridMateriaItem：ManagerまたはCanvasが見つかりません。"
            );
            return;
        }

        originalParent = transform.parent;
        originalPosition = rectTransform.anchoredPosition;
        originalSizeDelta = rectTransform.sizeDelta;
        originalAnchorMin = rectTransform.anchorMin;
        originalAnchorMax = rectTransform.anchorMax;
        originalPivot = rectTransform.pivot;

        // 杖のマス目に置かれていたか確認
        wasPlaced = originalParent == gridManager.GridRoot;

        if (wasPlaced)
        {
            originalCell = new Vector2Int(
                Mathf.RoundToInt(
                    originalPosition.x / gridManager.CellSize
                ),
                Mathf.RoundToInt(
                    -originalPosition.y / gridManager.CellSize
                )
            );

            // ドラッグ中だけ占有状態を解除
            gridManager.RemoveItem(this);
        }

        // マテリア左上のワールド座標
        Vector3 topLeftWorld = rectTransform.TransformPoint(
            new Vector3(
                -rectTransform.rect.width * rectTransform.pivot.x,
                rectTransform.rect.height *
                    (1f - rectTransform.pivot.y),
                0f
            )
        );

        transform.SetParent(canvas.transform, true);

        rectTransform.anchorMin = new Vector2(0f, 1f);
        rectTransform.anchorMax = new Vector2(0f, 1f);
        rectTransform.pivot = new Vector2(0f, 1f);
        rectTransform.position = topLeftWorld;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 pointerLocal))
        {
            dragOffset =
                pointerLocal - (Vector2)rectTransform.localPosition;
        }

        canvasGroup.blocksRaycasts = false;

        isDragging = true;
        currentDraggingItem = this;

        RefreshShapeVisuals();
    }

    // ドラッグ中
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 pointerLocal))
        {
            rectTransform.localPosition = pointerLocal - dragOffset;
        }

        Vector2 topLeftScreen =
            RectTransformUtility.WorldToScreenPoint(
                eventData.pressEventCamera,
                rectTransform.position
            );

        gridManager.UpdatePlacementPreview(
            this,
            topLeftScreen,
            eventData.pressEventCamera
        );
    }

    // Rキーで90度回転
    private void Update()
    {
        if (!isDragging)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            RotateShape();

            Camera cam =
                canvas.renderMode == RenderMode.ScreenSpaceOverlay
                    ? null
                    : canvas.worldCamera;

            Vector2 topLeftScreen =
                RectTransformUtility.WorldToScreenPoint(
                    cam,
                    rectTransform.position
                );

            gridManager.UpdatePlacementPreview(
                this,
                topLeftScreen,
                cam
            );
        }
    }

    // ドラッグ終了
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        isDragging = false;
        canvasGroup.blocksRaycasts = true;
        currentDraggingItem = null;

        gridManager.ClearPreview();

        Vector2 topLeftScreen =
            RectTransformUtility.WorldToScreenPoint(
                eventData.pressEventCamera,
                rectTransform.position
            );

        bool placed = gridManager.TryPlace(
            this,
            topLeftScreen,
            eventData.pressEventCamera
        );

        if (!placed)
        {
            if (wasPlaced)
            {
                // もともと装着済みなら元の位置に戻す
                gridManager.RestorePlacement(
                    this,
                    originalCell
                );
            }
            else
            {
                // 新規装着失敗なら在庫位置に戻す
                RestoreOriginalPosition();
            }
        }
    }

    // ドラッグ失敗時に元の位置へ戻す
    private void RestoreOriginalPosition()
    {
        transform.SetParent(originalParent, false);

        rectTransform.anchorMin = originalAnchorMin;
        rectTransform.anchorMax = originalAnchorMax;
        rectTransform.pivot = originalPivot;
        rectTransform.sizeDelta = originalSizeDelta;
        rectTransform.anchoredPosition = originalPosition;

        rectTransform.localScale = Vector3.one;
        rectTransform.localRotation = Quaternion.identity;

        RefreshShapeVisuals();
    }

    // 配置済みマテリアをクリックして取り外す
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isDragging || !wasPlaced)
            return;

        if (gridManager == null)
            gridManager = FindFirstObjectByType<WandGridManager>();

        if (gridManager == null)
            return;

        gridManager.RemoveItem(this);

        ReturnToInventory();

        Debug.Log("マテリアを取り外しました：" + name);
    }

    // 在庫に戻す
    public void ReturnToInventory()
    {
        if (inventoryParent == null)
        {
            Debug.LogWarning(
                "マテリアの元の在庫位置が見つかりません：" + name
            );
            return;
        }

        // 杖に装着されていたものだけ所持数を返却
        if (wasPlaced)
        {
            WordsManager.AddWords(wordsID, 1);

            Debug.Log(
                "マテリアを1個返却しました。ID：" + wordsID
            );
        }

        if (gridManager != null)
            gridManager.RemoveItem(this);

        transform.SetParent(inventoryParent, false);

        transform.SetSiblingIndex(
            Mathf.Clamp(
                inventorySiblingIndex,
                0,
                Mathf.Max(0, inventoryParent.childCount - 1)
            )
        );

        rectTransform.anchorMin = inventoryAnchorMin;
        rectTransform.anchorMax = inventoryAnchorMax;
        rectTransform.pivot = inventoryPivot;
        rectTransform.sizeDelta = inventorySizeDelta;
        rectTransform.anchoredPosition = inventoryPosition;

        rectTransform.localScale = Vector3.one;
        rectTransform.localRotation = Quaternion.identity;

        canvasGroup.blocksRaycasts = true;

        // 二重返却を防止
        wasPlaced = false;
        isDragging = false;

        RefreshShapeVisuals();

        Debug.Log("マテリアを在庫に戻しました：" + name);
    }

    // 90度回転
    public void RotateShape()
    {
        if (!isDragging)
            return;

        for (int i = 0; i < shape.Count; i++)
        {
            Vector2Int old = shape[i];

            shape[i] = new Vector2Int(
                old.y,
                -old.x
            );
        }

        NormalizeShape();
        RefreshShapeVisuals();

        Debug.Log("マテリアを90度回転しました。");
    }

    // 形状の座標を0から始まるように調整
    private void NormalizeShape()
    {
        int minX = int.MaxValue;
        int minY = int.MaxValue;

        foreach (Vector2Int cell in shape)
        {
            minX = Mathf.Min(minX, cell.x);
            minY = Mathf.Min(minY, cell.y);
        }

        for (int i = 0; i < shape.Count; i++)
        {
            shape[i] -= new Vector2Int(minX, minY);
        }
    }

    // マテリアの形状を表示
    public void RefreshShapeVisuals()
    {
        if (rectTransform == null)
            return;

        if (gridManager == null)
            gridManager = FindFirstObjectByType<WandGridManager>();

        if (gridManager == null)
            return;

        for (int i = rectTransform.childCount - 1; i >= 0; i--)
        {
            Transform child = rectTransform.GetChild(i);

            if (child.name.StartsWith("ShapeCell_"))
                Destroy(child.gameObject);
        }

        int maxX = 0;
        int maxY = 0;

        foreach (Vector2Int cell in shape)
        {
            maxX = Mathf.Max(maxX, cell.x);
            maxY = Mathf.Max(maxY, cell.y);
        }

        float size = gridManager.CellSize;

        rectTransform.sizeDelta = new Vector2(
            (maxX + 1) * size,
            (maxY + 1) * size
        );

        foreach (Vector2Int cell in shape)
        {
            GameObject visual = new GameObject(
                $"ShapeCell_{cell.x}_{cell.y}",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image)
            );

            visual.transform.SetParent(rectTransform, false);

            RectTransform rect =
                visual.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);

            rect.sizeDelta = new Vector2(
                size - 4f,
                size - 4f
            );

            rect.anchoredPosition = new Vector2(
                cell.x * size + 2f,
                -cell.y * size - 2f
            );

            Image image = visual.GetComponent<Image>();

            image.color = materiaColor;
            image.sprite = rootImage.sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }
    }

    // 配置成功時に呼ぶ
    public void SetPlaced(Vector2Int cell)
    {
        originalCell = cell;
        wasPlaced = true;
    }

    // 回転ボタン用
    public static void RotateCurrent()
    {
        if (currentDraggingItem != null)
        {
            currentDraggingItem.RotateShape();
        }
    }
}
