using System;
using UnityEngine;

public class PausePanelUI : MonoBehaviour
{
    public static event Action ResumeGame;

    public void ResumeGameClicked()
    {
        ResumeGame?.Invoke();
        gameObject.SetActive(false);
    }
}
