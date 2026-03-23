using UnityEngine;

public class PlayerMove : MonoBehaviour
{

    public CharacterController2D controller;
    public PlayerCombat combat;
    public float runSpeed = 50f;
    float horizontalMove = 0f;
    bool jump = false;

    public float dashLength = 5f;
    public float nextDashTime = 0f;
    public bool isDashing = false;
    public float dashPower = 2f;
    float dashTimeLeft;
    public float dashRate = 2f;
    public bool canMove = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
        if (Input.GetButtonDown("Jump")){jump = true;}
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= nextDashTime && combat.StaminaCheck(10)){Dash();}

    }

    void FixedUpdate()
    {
        if (canMove && !combat.isShielded){
        if (isDashing == true)
        {
            //Debug.Log("DASHING");
            controller.Move(transform.localScale.x * runSpeed * Time.fixedDeltaTime * dashPower, false, false);
            dashTimeLeft -= Time.fixedDeltaTime;
            if (dashTimeLeft <= 0){
                isDashing = false;
            }
        }
        else {
            controller.Move(horizontalMove * Time.fixedDeltaTime, false, jump);
        }}
        else {controller.Move(0, false, false);}
        jump = false;
    }

    void Dash()
    {
        isDashing = true;
        dashTimeLeft = dashLength;
        nextDashTime = Time.time + 1f/dashRate;
        if (MainManager.Instance.botState)
        {
            bool towardsDash = (MainManager.InstanceEC.move.GetPlayerDistance() >= 0 && controller.getDirection())
                            || (MainManager.InstanceEC.move.GetPlayerDistance() < 0 && !controller.getDirection());
            Debug.Log("We Are Dashing Towards:" + towardsDash);
            if (towardsDash) combat.CheckComboRoutine(2);
            else combat.CheckComboRoutine(3);

        }
    }
}
