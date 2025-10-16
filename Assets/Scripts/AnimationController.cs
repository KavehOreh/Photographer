using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationController : MonoBehaviour
{
    public Animator playerAnimator;


    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            playerAnimator.SetBool("Walk", true);
        }
        else if (Input.GetKey(KeyCode.Space))
        {
            playerAnimator.SetBool("Jump", true);
        }
        else
        {
            playerAnimator.SetBool("Walk", false);
        }

     

        
    }
}
