using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class RiderWatch : MonoBehaviour
{
    private static readonly int CheckWatch = Animator.StringToHash("CheckWatch");
    private static readonly int IsJump = Animator.StringToHash("isJump");

    [SerializeField] private float minInterval = 1f;
    [SerializeField] private float maxInterval = 2f;

    private Animator riderAnimator;
    private GameManager gameManager;

    private void Awake()
    {
        riderAnimator = GetComponent<Animator>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minInterval, Mathf.Max(minInterval, maxInterval)));

            if (gameManager != null && gameManager.IsGameOver) yield break;
            if (!riderAnimator.GetBool(IsJump))
                riderAnimator.SetTrigger(CheckWatch);
        }
    }
}
