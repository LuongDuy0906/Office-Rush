using UnityEngine;

public class CoinSpin : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0, 90f, 0);

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);
    }
}
