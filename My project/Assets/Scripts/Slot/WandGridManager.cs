
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WandGridManager : MonoBehaviour
{
    [Header("杖のマス目")]
    [SerializeField] private RectTransform gridRoot;

    [SerializeField, Min(1)]
    private int gridWidth = 6;

    [SerializeField, Min(1)]
    private int gridHeight = 4;

    [SerializeField, Min(10)]
    private float cellSize = 64f;

    [Header("マス目の見た目")]
    [SerializeField]
    private Color cellColor =
        new Color(0.2f, 0.2f, 0.2f, 0.8f);

    [Header("配置プレビュー")]
    [SerializeField]
    private Color canPlaceColor =
        new Color(0f, 1f, 0.2f, 0.45f);

    [SerializeField]
    private Color cannotPlaceColor =
        new Color(1f, 0f, 0f, 0.45f);

    private readonly Dictionary<Vector2Int, GridMateriaItem>
        occupiedCells =
            new Dictionary<Vector2Int, GridMateriaItem>();

    private readonly List<GameObject> gridCells =
        new List<GameObject>();

    private readonly List<Image> previewCells =
        new List<Image>();

    private bool isGridVisible = false;

    public float CellSize => cellSize;
    public RectTransform GridRoot => gridRoot;
    public bool IsGridVisible => isGridVisible;

    private void Awake()
    {
        if (gridRoot == null)
        {
            Debug.LogError(
                "WandGridManager：Grid Rootが設定されていません。"
            );

            enabled = false;
            return;
        }

        CreateGrid();
        HideGrid();
    }

    // グリッド生成
    private void CreateGrid()
    {
        foreach (GameObject cell in gridCells)
        {
            if (cell != null)
                Destroy(cell);
        }

        gridCells.Clear();
        occupiedCells.Clear();

        gridRoot.pivot = new Vector2(0f, 1f);

        gridRoot.sizeDelta = new Vector2(
            gridWidth * cellSize,
            gridHeight * cellSize
        );

        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                GameObject cell = new GameObject(
                    $"GridCell_{x}_{y}",
                    typeof(RectTransform),
                    typeof(CanvasRenderer),
                    typeof(Image)
                );

                cell.transform.SetParent(gridRoot, false);

                RectTransform rect =
                    cell.GetComponent<RectTransform>();

                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0f, 1f);

                rect.sizeDelta = new Vector2(
                    cellSize - 2f,
                    cellSize - 2f
                );

                rect.anchoredPosition = new Vector2(
                    x * cellSize + 1f,
                    -y * cellSize - 1f
                );

                Image image = cell.GetComponent<Image>();

                image.color = cellColor;
                image.raycastTarget = false;

                gridCells.Add(cell);
            }
        }

        Debug.Log(
            $"杖のマス目を作成：{gridWidth}×{gridHeight}"
        );
    }

    // グリッド表示
    public void ShowGrid()
    {
        isGridVisible = true;

        foreach (GameObject cell in gridCells)
        {
            if (cell != null)
                cell.SetActive(true);
        }

        Debug.Log("杖のマス目を表示しました。");
    }

    // 杖を外すときに呼ぶ
    public void HideGrid()
    {
        ClearPreview();

        ReturnAllMateriaToInventory();

        isGridVisible = false;

        foreach (GameObject cell in gridCells)
        {
            if (cell != null)
                cell.SetActive(false);
        }

        Debug.Log("杖のマス目を非表示にしました。");
    }

    // 配置済みマテリアをすべて在庫へ戻す
    private void ReturnAllMateriaToInventory()
    {
        HashSet<GridMateriaItem> items =
            new HashSet<GridMateriaItem>();

        foreach (var pair in occupiedCells)
        {
            if (pair.Value != null)
                items.Add(pair.Value);
        }

        // 先に占有状態を空にする
        occupiedCells.Clear();

        foreach (GridMateriaItem item in items)
        {
            if (item != null)
            {
                // ReturnToInventory内で所持数を返却
                item.ReturnToInventory();
            }
        }

        Debug.Log(
            "配置済みマテリアをすべて回収しました。"
        );
    }

    // ドラッグ中の配置プレビュー
    public void UpdatePlacementPreview(
        GridMateriaItem item,
        Vector2 screenPosition,
        Camera eventCamera)
    {
        if (!isGridVisible || item == null)
        {
            ClearPreview();
            return;
        }

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            gridRoot,
            screenPosition,
            eventCamera,
            out Vector2 localPoint))
        {
            ClearPreview();
            return;
        }

        int startX =
            Mathf.FloorToInt(localPoint.x / cellSize);

        int startY =
            Mathf.FloorToInt(-localPoint.y / cellSize);

        bool canPlace = CanPlace(
            item,
            startX,
            startY
        );

        ShowPreview(
            item,
            startX,
            startY,
            canPlace
        );
    }

    // プレビュー表示
    private void ShowPreview(
        GridMateriaItem item,
        int startX,
        int startY,
        bool canPlace)
    {
        ClearPreview();

        Color previewColor =
            canPlace ? canPlaceColor : cannotPlaceColor;

        foreach (Vector2Int offset in item.Shape)
        {
            GameObject preview = new GameObject(
                "MateriaPreview",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image)
            );

            preview.transform.SetParent(gridRoot, false);

            RectTransform rect =
                preview.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);

            rect.sizeDelta = new Vector2(
                cellSize - 4f,
                cellSize - 4f
            );

            rect.anchoredPosition = new Vector2(
                (startX + offset.x) * cellSize + 2f,
                -(startY + offset.y) * cellSize - 2f
            );

            Image image = preview.GetComponent<Image>();

            image.color = previewColor;
            image.raycastTarget = false;

            previewCells.Add(image);
        }
    }

    // プレビューを消す
    public void ClearPreview()
    {
        foreach (Image image in previewCells)
        {
            if (image != null)
                Destroy(image.gameObject);
        }

        previewCells.Clear();
    }

    // マテリアを配置
    public bool TryPlace(
        GridMateriaItem item,
        Vector2 screenPosition,
        Camera eventCamera)
    {
        ClearPreview();

        if (!isGridVisible || item == null)
            return false;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            gridRoot,
            screenPosition,
            eventCamera,
            out Vector2 localPoint))
        {
            return false;
        }

        int startX =
            Mathf.FloorToInt(localPoint.x / cellSize);

        int startY =
            Mathf.FloorToInt(-localPoint.y / cellSize);

        // 配置可能か確認
        if (!CanPlace(item, startX, startY))
        {
            Debug.Log("この場所には配置できません。");
            return false;
        }

        // 在庫から新しく装着するときだけ消費
        if (!item.WasPlaced)
        {
            if (!WordsManager.UseWords(item.WordsID))
            {
                Debug.LogWarning(
                    "マテリアの所持数が足りません。ID：" +
                    item.WordsID
                );

                return false;
            }

            Debug.Log(
                "マテリアを1個消費しました。ID：" +
                item.WordsID
            );
        }

        // 配置済みマテリアの移動なら消費しない
        PlaceAtCell(item, startX, startY);

        return true;
    }

    // 配置可能か確認
    private bool CanPlace(
        GridMateriaItem item,
        int startX,
        int startY)
    {
        foreach (Vector2Int offset in item.Shape)
        {
            int x = startX + offset.x;
            int y = startY + offset.y;

            // マス目の外側なら配置不可
            if (x < 0 || x >= gridWidth ||
                y < 0 || y >= gridHeight)
            {
                return false;
            }

            Vector2Int cell = new Vector2Int(x, y);

            // 他のマテリアがあれば配置不可
            if (occupiedCells.ContainsKey(cell))
                return false;
        }

        return true;
    }

    // マス目に吸着させて配置
    private void PlaceAtCell(
        GridMateriaItem item,
        int startX,
        int startY)
    {
        foreach (Vector2Int offset in item.Shape)
        {
            Vector2Int cell = new Vector2Int(
                startX + offset.x,
                startY + offset.y
            );

            occupiedCells[cell] = item;
        }

        item.transform.SetParent(gridRoot, false);

        RectTransform rect =
            item.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);

        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;

        rect.anchoredPosition = new Vector2(
            startX * cellSize,
            -startY * cellSize
        );

        item.SetPlaced(
            new Vector2Int(startX, startY)
        );

        item.RefreshShapeVisuals();

        Debug.Log(
            $"マテリア配置成功：X={startX}, Y={startY}"
        );
    }

    // マテリアをマス目から取り除く
    public void RemoveItem(GridMateriaItem item)
    {
        if (item == null)
            return;

        List<Vector2Int> removeList =
            new List<Vector2Int>();

        foreach (var pair in occupiedCells)
        {
            if (pair.Value == item)
                removeList.Add(pair.Key);
        }

        foreach (Vector2Int cell in removeList)
        {
            occupiedCells.Remove(cell);
        }
    }

    // 配置失敗時に元の位置へ戻す
    public void RestorePlacement(
        GridMateriaItem item,
        Vector2Int cell)
    {
        if (item == null || !isGridVisible)
            return;

        if (CanPlace(item, cell.x, cell.y))
        {
            PlaceAtCell(
                item,
                cell.x,
                cell.y
            );
        }
        else
        {
            Debug.LogWarning(
                "マテリアを元の位置に戻せませんでした。"
            );
        }
    }
}
