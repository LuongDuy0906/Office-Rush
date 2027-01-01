using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class AchievementMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject homeMenu;
    [SerializeField] private RectTransform content;
    [SerializeField] private AchievementCardUI cardTemplate;
    [SerializeField] private Text statusText;
    [SerializeField] private ScrollRect scroll;

    private void OnEnable()
    {
        foreach (Transform child in content)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        try
        {
            AchievementData[] definitions = homeMenu.GetComponent<HomeMenu>().Achievements;
            AchievementProgressData progress = AchievementProgressStorage.Load(AchievementProgressStorage.FilePath);
            HistoryData history = HistoryStorage.Load(HistoryStorage.FilePath);
            string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            statusText.text = "Chưa có thành tựu.";
            statusText.gameObject.SetActive(definitions.Length == 0);

            foreach (AchievementData definition in definitions)
            {
                AchievementCardUI card = Instantiate(cardTemplate, content);
                card.name = "Achievement_" + definition.Id;
                int current = AchievementProgressReader.GetCurrent(definition, progress, history, today);
                card.Show(definition, current);
                card.gameObject.SetActive(true);
            }

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            scroll.verticalNormalizedPosition = 1;
        }
        catch (Exception exception)
        {
            statusText.text = "Không thể đọc tiến trình thành tựu. Vui lòng thử lại.";
            statusText.gameObject.SetActive(true);
            Debug.LogError($"Cannot display achievements: {exception.Message}");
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
