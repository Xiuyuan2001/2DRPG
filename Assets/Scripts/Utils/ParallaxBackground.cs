using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

//public class ParallaxBackground : MonoBehaviour
//{
//    private GameObject cam;

//    [SerializeField] private float parallaxEffect;          // 天空背景跟随相机移动 - parallaxEffect = 1； 城堡Effect == 0.9 , 视差效果；

//    private float xPosition;
//    private float length;               // 背景图长度；

//    private void Start()
//    {
//        cam = GameObject.Find("Main Camera");

//        length = GetComponent<SpriteRenderer>().bounds.size.x;


//        xPosition = transform.position.x;       // BG_pos
//    }

//    private void Update()
//    {
//        float distanceToMove = cam.transform.position.x * parallaxEffect;
//        float distanceMoved = cam.transform.position.x * (1 - parallaxEffect);

//        transform.position = new Vector3(xPosition + distanceToMove, transform.position.y);

//        if (distanceMoved > xPosition + length)
//            xPosition += length;
//        else if (distanceMoved < xPosition - length)
//            xPosition -= length;
//    }
//}

public class ParallaxBackground : MonoBehaviour
{
    private Transform cam;
    [SerializeField] private float parallaxEffect;
    private float spriteLength;
    private Vector2 bgStartPos;
    private Vector2 camStartPos;

    private void Start()
    {
        cam = Camera.main.transform;
        bgStartPos = transform.position;
        camStartPos = cam.position;
        spriteLength = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void Update()
    {
        float parallaxOffset = (cam.position.x - camStartPos.x) * parallaxEffect;
        float distFromCam = (cam.position.x - camStartPos.x) * (1 - parallaxEffect);

        transform.position = new Vector3(bgStartPos.x + parallaxOffset, transform.position.y);

        if (distFromCam > transform.position.x + spriteLength)
            bgStartPos = new Vector2(spriteLength + bgStartPos.x,bgStartPos.y);
        else if(distFromCam < transform.position.x - spriteLength)
            bgStartPos = new Vector2(bgStartPos.x - spriteLength, bgStartPos.y);

    }
}
