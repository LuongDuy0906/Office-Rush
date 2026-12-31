using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class HistoryRunUI : MonoBehaviour
{
    [SerializeField] private Text timeText;
    [SerializeField] private Text coinText;
    [SerializeField] private Text distanceText;
    [SerializeField] private GameObject details;
    [SerializeField] private Text detailsText;

    private Button button;
    private HistoryRun currentRun;

    private void Awake() => button = GetComponent<Button>();
    private void OnEnable() => button.onClick.AddListener(ToggleDetails);
    private void OnDisable() => button.onClick.RemoveListener(ToggleDetails);

    public void Show(HistoryRun run)
    {
        currentRun = run;
        details.SetActive(false);
        timeText.text = run.timePlay;
        coinText.text = run.coin.ToString("N0", CultureInfo.InvariantCulture);
        distanceText.text = Mathf.RoundToInt(run.distance).ToString("N0", CultureInfo.InvariantCulture) + " m";
        detailsText.text = BuildItemDetails(run);
    }

    public void ToggleDetails()
    {
        if (currentRun == null) return;

        bool expanded = !details.activeSelf;
        details.SetActive(expanded);

        // The enclosing day card and scroll content grow with the expanded row.
        ScrollRect scroll = GetComponentInParent<ScrollRect>();
        if (scroll != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
    }

    public static string BuildItemDetails(HistoryRun run)
    {
        var text = new StringBuilder();
        text.Append("Tổng vật phẩm đã dùng: ").Append(run.totalItemUsed);

        if (run.itemUsed == null || run.itemUsed.Count == 0)
        {
            text.Append("\nKhông sử dụng vật phẩm trong lượt này.");
        }
        else
        {
            foreach (HistoryItemUsed item in run.itemUsed)
            {
                if (item == null) continue;
                text.Append("\n• ").Append(item.itemId).Append("  × ").Append(item.quantity);
            }
        }

        return text.ToString();
    }
}
