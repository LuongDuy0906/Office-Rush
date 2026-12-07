using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class RiderWatch : MonoBehaviour
{
    private static readonly int CheckWatch = Animator.StringToHash("CheckWatch");
    private static readonly int IsJump = Animator.StringToHash("isJump");

    private Animator riderAnimator;
    private GameManager gameManager;

    private void Awake()
    {
        riderAnimator = GetComponent<Animator>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    void OnEnable()
    {
        GameManager.SpeedUpdated += HandleSpeedUpdated;    
    }

    void OnDisable()
    {
        GameManager.SpeedUpdated -= HandleSpeedUpdated;
    }

    private void HandleSpeedUpdated()
    {
        if (gameManager != null && gameManager.IsGameOver) return;
        if (!riderAnimator.GetBool(IsJump))
            riderAnimator.SetTrigger(CheckWatch);
    }
}
