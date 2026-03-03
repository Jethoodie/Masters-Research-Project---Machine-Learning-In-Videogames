using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    //public CharacterController2D controller;
    float moveH = 0f;
    //private Animator anim;
    //private float move;
    private Rigidbody2D rb;
    private Vector2 newVel;
    private Vector2 smoothMoveInp;
    private Vector2 smoothInpVel;

    //Start called before 1st frame
    void Start()
    {
    //anim = GetComponent<Animator>();
    rb = GetComponent<Rigidbody2D>();
    }

    //Update called once per frame
    void Update() {
    moveH = Input.GetAxisRaw("Horizontal");
    //Vector2 direction = new Vector2(moveH, 0);
    newVel = new Vector2(moveH * speed, rb.linearVelocity.y);
    smoothMoveInp = Vector2.SmoothDamp(smoothMoveInp, newVel, ref smoothInpVel, 0.1f);

    rb.linearVelocity = newVel * speed;

    }

    //void FixedUpdate() {
    //    newVel = new Vector2(moveH * speed, rb.linearVelocity.y);
    //    smoothMoveInp = Vector2.SmoothDamp(smoothMoveInp, newVel, ref smoothInpVel, 0.1f);

      //  rb.linearVelocity = newVel * speed;}

    
}
