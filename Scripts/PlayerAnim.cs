using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    Animator anim;

    string currentAnim = "up";

    public float moveSpeed = 3f;

    void Start()
    {
        anim = GetComponent<Animator>();
        anim.Play("up");
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        
        //transform.position += new Vector3(x, y, 0) * moveSpeed * Time.deltaTime;

        
        if (x > 0)
        {
            PlayAnim("right");
        }
        else if (x < 0)
        {
            PlayAnim("left");
        }
        else if (y > 0)
        {
            PlayAnim("up");
        }
        else if (y < 0)
        {
            PlayAnim("down");
        }
    }

    void PlayAnim(string name)
    {
        if (currentAnim == name) return;

        currentAnim = name;
        anim.Play(name);
    }
}
