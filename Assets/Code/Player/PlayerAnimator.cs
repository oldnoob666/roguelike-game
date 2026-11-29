using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }


    private void Update()
    {
        SetAnimation();
    }

    

    private void SetAnimation()
    {
        if(Mathf.Abs(rb.velocity.x) >8 || Mathf.Abs(rb.velocity.y) >8)
        {
            anim.SetBool("isWalk",true);
        }
        else
        {
            anim.SetBool("isWalk", false);
        }

        if(rb.velocity.x > 7 &&  rb.velocity.y > 7)
        {
            anim.SetBool("isRightUp", true);
            
        }
        else
        {
            anim.SetBool("isRightUp", false);
        }

        if (rb.velocity.x > 7 && rb.velocity.y < -7)
        {
            anim.SetBool("isRightDown", true);

        }
        else
        {
            anim.SetBool("isRightDown", false);
        }


        if (rb.velocity.x < -7 && rb.velocity.y < -7)
        {
            anim.SetBool("isLeftDown", true);

        }
        else
        {
            anim.SetBool("isLeftDown", false);
        }

        if (rb.velocity.x < -7 && rb.velocity.y > 7)
        {
            anim.SetBool("isLeftUp", true);

        }
        else
        {
            anim.SetBool("isLeftUp", false);
        }



        //anim.SetFloat("X",rb.velocity.x);
        //anim.SetFloat("Y",rb.velocity.y);
    }


    


}
