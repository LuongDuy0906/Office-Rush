using System;
using UnityEngine;
using UnityEngine.UI;

public class HistoryMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject homeMenu;
    [SerializeField] private RectTransform content;
    [SerializeField] private HistoryDayUI dayTemplate;
    [SerializeField] private Text statusText;
    [SerializeField] private ScrollRect scroll;

    private void OnEnable()
    {
        // Disable old entries immediately so layout does not include pending destroys.
        foreach (Transform child in content)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        try
        {
            HistoryData history = HistoryStorage.Load(HistoryStorage.FilePath);
            statusText.text = "Chưa có lịch sử. Hãy bắt đầu một lượt chạy!";
            statusText.gameObject.SetActive(history.days.Count == 0);
            history.days.Sort((a, b) => string.CompareOrdinal(b.date, a.date));
            foreach (HistoryDay day in history.days)
            {
                HistoryDayUI card = Instantiate(dayTemplate, content);
                card.name = "Day_" + day.date;
                card.Show(day);
                card.gameObject.SetActive(true);
            }
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            scroll.verticalNormalizedPosition = 1;
        }
        catch (Exception exception)
        {
            statusText.text = "Không thể đọc lịch sử. Vui lòng thử lại.";
            statusText.gameObject.SetActive(true);
            Debug.LogError($"Cannot display history: {exception.Message}");
        }
    }

    public void Open()
    {
        homeMenu.SetActive(false);
        gameObject.SetActive(true);
    }

    public void Close()
    {
        homeMenu.SetActive(true);
        gameObject.SetActive(false);
    }
}
