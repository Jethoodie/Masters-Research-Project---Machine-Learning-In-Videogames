using UnityEngine;
using System.Collections;
using Unity.Behavior;

public class EnemyMove : MonoBehaviour
{

    public CharacterController2D Econtroller;
    public BehaviorGraphAgent bAgent;
    public EnemyCombat combat;
    public Transform PlayerLoc;
    public Transform EnemyLoc;
    public float ErunSpeed = 50f;
    float horizontalMove = 0f;
    public bool jump = false;
    public float dashLength = 5f;
    public float nextDashTime = 0f;
    public bool isDashing = false;
    public float dashPower = 2f;
    float dashTimeLeft;
    public float dashRate = 2f;
    public bool canMove = true;
    float targetLocation;
    bool approach = false;
    bool botActive = true;
    //BlackboardVariable bhJump;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Econtroller.Flip();
        if(MainManager.Instance != null && !MainManager.Instance.botState){botActive = false;}
        //doApproach(0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        //horizontalMove = Input.GetAxisRaw("EHorizontal") * ErunSpeed;

        //bAgent.GetVariable("Jump", out bhJump);

        //bAgent.BlackboardReference.GetVariable("Jump, out bhJump");
        
        //Decisions made if bot is not active
        if (!botActive){
            horizontalMove = Input.GetAxisRaw("EHorizontal") * ErunSpeed;
            if (Input.GetButtonDown("EJump")){jump = true;}
            if (Input.GetKeyDown(KeyCode.H) && Time.time >= nextDashTime && combat.StaminaCheck(10)){Dash();}
        }


        //Implementing AI controller:
        if (approach == true){
            if ((EnemyLoc.position.x <= targetLocation + 0.3f) && (EnemyLoc.position.x >= targetLocation - 0.3f)){
                approach = false;
                horizontalMove = 0;
            }
            else {
                if (targetLocation < EnemyLoc.position.x){
                    horizontalMove = -1 * ErunSpeed;
                }
                else {horizontalMove = ErunSpeed;}
            }
        } 
    }

    void FixedUpdate()
    {
        if (canMove && !combat.isShielded){
        if (isDashing == true)
        {
            //Debug.Log("DASHING");
            Econtroller.Move(transform.localScale.x * ErunSpeed * Time.fixedDeltaTime * dashPower, false, false);
            dashTimeLeft -= Time.fixedDeltaTime;
            if (dashTimeLeft <= 0){
                isDashing = false;
            }
        }
        else {
            Econtroller.Move(horizontalMove * Time.fixedDeltaTime, false, jump);
        }}
        else {Econtroller.Move(0, false, false);}
        jump = false;
    }

    public void BotDash()
    {
        if (Time.time >= nextDashTime && combat.StaminaCheck(10)){Dash();}
    }

    public void Dash()
    {
        isDashing = true;
        dashTimeLeft = dashLength;
        nextDashTime = Time.time + 1f/dashRate;

    }

    public void doApproach(float distRatio)
    {
        approach = true;
        if (distRatio > 0) targetLocation = MainManager.Instance.CalcTargetLoc(true);
        else targetLocation = MainManager.Instance.CalcTargetLoc(false);

        //Original Code, which is now redundant
        //targetLocation = EnemyLoc.position.x - (EnemyLoc.position.x - PlayerLoc.position.x)*distRatio;

        //if (targetLocation <= -8.4) targetLocation = -8.4f;
        //if (targetLocation >= 8.4) targetLocation = 8.4f;


        //Debug.Log(distRatio);
        //Debug.Log(EnemyLoc.position.x);
        //Debug.Log(PlayerLoc.position.x);
        //Debug.Log(targetLocation);
    }

    public void SetTargetLocation (float location){
        approach = true;
        targetLocation = location;
        }
    



    public float GetPlayerDistance()
    {
        //Debug.Log(EnemyLoc.position.x - PlayerLoc.position.x);
        return EnemyLoc.position.x - PlayerLoc.position.x;
    }

    public float GetPlayerLocation() {return PlayerLoc.position.x;}

    public bool IsApproaching(){return approach;}
}
