using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraTransform : MonoBehaviour
{
    [SerializeField] private List<Transform> cameraPosition;
    [SerializeField] private float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Application.targetFrameRate = 60;
        Time.timeScale = 1;
        StartCoroutine(CameraTransformAfter3Second());
    }

    // Update is called once per frame
    void Update()
    {
        CameraMovement();
    }

    private IEnumerator CameraTransformAfter3Second()
    {
        while(cameraPosition.Count > 0)
        {
            for(int i = 0; i < cameraPosition.Count; i++)
            {
                transform.position = cameraPosition[i].position;
                transform.rotation = cameraPosition[i].rotation;
                yield return new WaitForSecondsRealtime(3f);
            }
        }
    }

    private void CameraMovement()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }
}
