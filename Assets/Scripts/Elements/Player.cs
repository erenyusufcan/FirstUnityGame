using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameDirector GameDirector;
    private Rigidbody _rb;
    public float speed = 3;
    public bool isAppleCollected=false;
    public bool canmove = true;
    

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            gameObject.SetActive(false);
            GameDirector.LevelFailed();


        }
        if (other.CompareTag("Collectable"))
        {
            other.gameObject.SetActive(false);
            isAppleCollected = true;
            GameDirector.LevelManager.AppleCollected();
        }

        if (other.CompareTag("Door") && isAppleCollected)
        {
            GameDirector.LevelCompleted();
            canmove = false;

        }
    }


    void Update()
    {
        if (!canmove)
        {
            _rb.velocity = Vector3.zero;
            return;
        }

        var direction=Vector3.zero;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = 6;
        }
        else
        {
            speed = 3;
        }
        if (Input.GetKey(KeyCode.W))
        {
            direction += Vector3.forward;
            
        }


        if(Input.GetKey(KeyCode.S))
        {
            direction += Vector3.back;
            
        }

        if(Input.GetKey(KeyCode.D))
        {
            direction += Vector3.right;
        }
           
            

        if (Input.GetKey(KeyCode.A))
        {

            direction += Vector3.left;
        }

        
        _rb.velocity= direction.normalized*speed;
       

        

    }
}
