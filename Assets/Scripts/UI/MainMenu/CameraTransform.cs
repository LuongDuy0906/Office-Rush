using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraTransform : MonoBehaviour
{
    [SerializeField] private List<Transform> cameraPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(CameraTransformAfter3Second());
    }

    // Update is called once per frame
    void Update()
    {
        //StartCoroutine(CameraTransformAfter3Second());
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
}
