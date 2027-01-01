using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class AchievementCardUI : MonoBehaviour
{
    [SerializeField] private Text titleText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Text progressText;
    [SerializeField] private Image progressFill;

    public void Show(AchievementData definition, int current)
    {
        titleText.text = definition.title;
        descriptionText.text = definition.description;
        progressText.text = current.ToString(CultureInfo.InvariantCulture) + " / " +
            definition.target.ToString(CultureInfo.InvariantCulture);
        float ratio = definition.target > 0 ? Mathf.Clamp01((float)current / definition.target) : 0;
        progressFill.rectTransform.anchorMax = new Vector2(ratio, 1);
    }
}
