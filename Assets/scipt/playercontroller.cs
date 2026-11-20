using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class playercontroller : MonoBehaviour
{
    public float movespeed = 15f; // speed at whch the paddle moves
    public float toplimit; // bottom limit of the paddle movement 
    public float botheight; // if true, use arrow keys; if false, use W and S 
    public bool usearrowKeys = false;
    public bool IA;
    public float IAFollowTolerance = 0.5f;
    public GameObject ball;
    void Update()
    {
       

        if (IA == false)
        {
            MovePaddle();
        }
        else
        {
            MovePaddleIA();
        }
    }
    void MovePaddle()
    {
        this.gameObject.transform.position = new Vector3(this . gameObject. transform.position.x ,ConstrainPaddle(),transform.position.z);

    }
    float ConstrainPaddle()
    {
        float nuevaY = this.gameObject.transform.position.y + (PaddleDirection() * movespeed * Time.deltaTime);
        if (nuevaY > toplimit)
        {
            nuevaY = toplimit;
        }
        if (nuevaY < botheight)
        {
            nuevaY = botheight;
        }
        return nuevaY;
    }
    void MovePaddleIA()
    {
        int direccion = 0;  
        float diferencia = ball.transform.position.y - transform.position.y;
        if (diferencia > IAFollowTolerance)
        {
            direccion = 1;
        }
        else if (diferencia < IAFollowTolerance)
        {
            direccion = -1;
        }
        float nuevaY = this.gameObject.transform.position.y + (direccion * movespeed * Time.deltaTime);

        if (nuevaY > toplimit)
        {
            nuevaY = toplimit;
        }
        if (nuevaY < botheight)
        {
            nuevaY = botheight;
        }
        transform.position =new Vector3(transform.position.x, nuevaY, transform.position.z); 
    }
   
    float PaddleDirection() 
    {
        float direccion = 0f;

        if (usearrowKeys == true)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                direccion = 1f;
                Debug.Log("W key is pressed");
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                direccion = -1f;
                Debug.Log("S key is pressed");
            }


        }

        else
        {
            if (Input.GetKey(KeyCode.W))
            {
                direccion = 1f;
            }
            if (Input.GetKey(KeyCode.S))
            {
                direccion = -1f;
            }
        }
        return direccion;
    }
}
