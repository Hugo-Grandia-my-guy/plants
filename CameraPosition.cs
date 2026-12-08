using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraPosition : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform MainCamera;

    public void Update()
    {
        transform.position = MainCamera.position;
    }

    
}
