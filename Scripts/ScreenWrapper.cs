using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenWrapper : MonoBehaviour
{
    private Vector2 pos;
    private float leftBound;
    private float rightBound;
    private float topBound;
    private float bottomBound;

    void Start()
    {
        float cameraHeight = Camera.main.orthographicSize * 2;
        float cameraWidth = cameraHeight * Screen.width / Screen.height;
        leftBound = -cameraWidth / 2;
        rightBound = cameraWidth / 2;
        topBound = cameraHeight / 2;
        bottomBound = -cameraHeight / 2;
    }

    void Update()
    {
        pos = transform.position;
        if (pos.x > rightBound) pos.x = leftBound;
        if (pos.x < leftBound) pos.x = rightBound;
        if (pos.y > topBound) pos.y = bottomBound;
        if (pos.y < bottomBound) pos.y = topBound;
        transform.position = pos;
    }
}
