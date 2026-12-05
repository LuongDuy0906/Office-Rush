using UnityEngine;

public class WheelRotation : MonoBehaviour
{
    [SerializeField] private Transform wheelCenter;
    [SerializeField] private float wheelRadius = 0.3f;

    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void Update()
    {
        float degrees = gameManager.CurrentSpeed * Time.deltaTime
                        / (2f * Mathf.PI * wheelRadius) * 360f;

        transform.RotateAround(wheelCenter.position, wheelCenter.right, degrees);
    }
}

