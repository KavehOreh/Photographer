using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhotoCamera : MonoBehaviour
{
    public GameObject photo;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.F))
        {
            photo.SetActive(true);
        }else if (Input.GetKey(KeyCode.D))
        {
            photo.SetActive(false);
        }
        
    }
}
