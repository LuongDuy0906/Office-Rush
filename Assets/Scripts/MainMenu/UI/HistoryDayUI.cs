using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class HistoryDayUI : MonoBehaviour
{
    [SerializeField] private Text dateText;
    [SerializeField] private Text totalsText;
    [SerializeField] private Transform rows;
    [SerializeField] private HistoryRunUI runTemplate;
    [SerializeField] private GameObject emptyMessage;

    public void Show(HistoryDay day)
    {
        DateTime date;
        dateText.text = DateTime.TryParseExact(day.date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out date) ? date.ToString("dd / MM / yyyy") : day.date;
        totalsText.text = $"{day.runs.Count} lượt  ·  {day.totalDayCoin:N0} xu  ·  {Mathf.RoundToInt(day.totalDayDistance):N0} m";
        emptyMessage.SetActive(day.runs.Count == 0);

        // Run order in the save is completion order; show the newest first.
        for (int i = day.runs.Count - 1; i >= 0; i--)
        {
            HistoryRunUI row = Instantiate(runTemplate, rows);
            row.name = "Run_" + day.runs[i].runId;
            row.Show(day.runs[i]);
            row.gameObject.SetActive(true);
        }
    }
}
