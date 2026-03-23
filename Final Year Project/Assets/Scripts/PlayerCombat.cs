using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PlayerCombat : MonoBehaviour
{
    public Animator animator;
    public Transform attackPoint;
    public Transform attackPointH;
    public LayerMask enemyLayers;
    public PlayerMove move;
    public Vector2 attackSize = new Vector2(1.5f, 0.8f);
    public Vector2 attackSizeH = new Vector2(1.5f, 0.8f);
    public int pMaxHealth = 100;
    public int currentHealth;
    public int maxStamina = 100;
    public int chargeRate = 2; //Note this is how much stamina is charged over 0.1 seconds (x10 to get actual rate)
    int stamina;
    public int maxShield = 100;
    public int chargeRateSh = 2;
    public bool isShielded = false;
    public int DepleteRateSh = 2;
    int shield;
    float shieldPercent;
    public int LightDmg = 7;
    public int HeavyDmg = 20;
    public float attackRateL = 2f;
    public float attackRateH = 1f;
    float nextAttackTime = 0f;
    float nextShieldTime = 0f;
    public StatusBar healthBar;
    public StatusBar staminaBar;
    public StatusBar shieldBar;
    public Transform shieldMask;
    public HeavyHitboxP hHitbox;
    bool botState;
    public List<string> combo = new List<string>{};
    float lastMoveTime;
    float shieldActiveTime;

    private Coroutine rechargeS;
    private Coroutine rechargeSh;
    private Coroutine depleteSh;
    private Coroutine cTracker;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = pMaxHealth;
        healthBar.SetMaxStatus(pMaxHealth);
        stamina = maxStamina;
        staminaBar.SetMaxStatus(maxStamina);
        shield = maxShield;
        shieldBar.SetMaxStatus(maxShield);
        shieldMask.GetComponent<Renderer>().enabled = false;
        botState = MainManager.Instance.botState;
        MainManager.InstancePC = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= nextAttackTime){
            if (Input.GetKeyDown(KeyCode.Q)){LightAttack();
            }
            if (Input.GetKeyDown(KeyCode.E)){HeavyAttack();
            }
        }

        if (Time.time >= nextShieldTime && shield > 0){
            if (Input.GetKeyDown(KeyCode.S)){
                if (rechargeSh != null) StopCoroutine(rechargeSh);
                isShielded = true;
                //Debug.Log("SHIELDED");
                //Debug.Log(Input.GetKeyDown(KeyCode.S));
                shieldMask.GetComponent<Renderer>().enabled = true;
                shieldActiveTime = Time.time;
                depleteSh = StartCoroutine(DepleteShield());
            }
        }
        if ((isShielded == true) && (Input.GetKeyUp(KeyCode.S))){
            isShielded = false;
            //Debug.Log("DESHIELDED");
            if (depleteSh != null) StopCoroutine(depleteSh);
            rechargeSh = StartCoroutine(RechargeShield(0f));
            shieldMask.GetComponent<Renderer>().enabled = false;
            CheckComboRoutine(4, Time.time - shieldActiveTime);
        }
        else if (isShielded == true && shield == 0){
            isShielded = false;
            //Debug.Log("DESHIELDED");
            if (depleteSh != null) StopCoroutine(depleteSh);
            rechargeSh = StartCoroutine(RechargeShield(1f));
            shieldMask.GetComponent<Renderer>().enabled = false;
            CheckComboRoutine(4, Time.time - shieldActiveTime);
        }
    
    }


    public void LightAttack()
    {

        //if (stamina >= 1){
        
        //nextAttackTime = Time.time + 1f / attackRateL;


        if (!move.isDashing && StaminaCheck(5)) {
        nextAttackTime = Time.time + 1f / attackRateL;

        PromptComboRoutine(0);
        animator.SetTrigger("LightAttack");}

    }

    public void HeavyAttack()
    {
        //if (stamina >= 1){

        //nextAttackTime = Time.time + 1f / attackRateH;}

        if (!move.isDashing && StaminaCheck(15)) {
        nextAttackTime = Time.time + 1f / attackRateH;

        PromptComboRoutine(1);
        animator.SetTrigger("HeavyAttack");}


    }

    public void PickAttack(int isH)
    {
        //if (isH == 1) {onHit(attackPointH, attackSizeH, HeavyDmg, true );}
        if(isH == 1){hHitbox.enableMe(true);}
        else {onHit(attackPoint, attackSize, LightDmg, false);}
    }

    public void disableHitbox(){hHitbox.enableMe(false);}

    public void onHit(Transform point, Vector2 size, int dmg, bool isH){

        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(point.position, size, 0f, enemyLayers);

        foreach(Collider2D enemy in hitEnemies){
            //Debug.Log("We hit" + enemy.name);
            enemy.GetComponent<EnemyCombat>().TakeDamage(dmg, isH);
        }
    }

    void OnDrawGizmosSelected(){
        Gizmos.DrawWireCube(attackPoint.position, attackSize);
        Gizmos.DrawWireCube(attackPointH.position, attackSizeH);
    }

    public void TakeDamage(int damage, bool isHeavy){

        if (isShielded == false){
            if (MainManager.Instance.inDef)MainManager.Instance.attacksLanded++;
            currentHealth -= damage;
            healthBar.SetStatus(currentHealth);

            if(currentHealth <= 0){Die();}
        }
        else if (isShielded == true && isHeavy){
            if (MainManager.Instance.inDef)MainManager.Instance.attacksLanded++;
            currentHealth -= damage;
            healthBar.SetStatus(currentHealth);
            //Debug.Log("Shield Broken");

            //Shield Interaction on Heavy
            isShielded = false;
            if (depleteSh != null) StopCoroutine(depleteSh);
            shield = 0;
            shieldBar.SetStatus(shield);
            rechargeSh = StartCoroutine(RechargeShield(2f));
            shieldMask.GetComponent<Renderer>().enabled = false;

        }
        else{if (MainManager.Instance.inDef)MainManager.Instance.blocksLanded++;}
    }

    public bool StaminaCheck(int staminaCost){
        if(stamina >= 1){
            stamina -= staminaCost;
            if (stamina < 0) stamina = 0;
            staminaBar.SetStatus(stamina);

            if (rechargeS != null) StopCoroutine(rechargeS);
            rechargeS = StartCoroutine(RechargeStamina());

            return true;
        }
        return false;
    }


    void Die(){
        Debug.Log("Player Dead");
        MainManager.Instance.RoundEnd(true);
    }

    private IEnumerator RechargeStamina() {
        yield return new WaitForSeconds(2f);

        while(stamina < maxStamina) {
            stamina += chargeRate;
            if(stamina > maxStamina) stamina = maxStamina;
            staminaBar.SetStatus(stamina);
            yield return new WaitForSeconds(.1f);
            
        }
    }

    private IEnumerator RechargeShield(float nextShield) {
        yield return new WaitForSeconds(nextShield);

        while(shield < maxShield) {
            shield += chargeRateSh;
            if(shield > maxShield) shield = maxShield;
            shieldBar.SetStatus(shield);
            yield return new WaitForSeconds(.1f);
            
        }
    }

    private IEnumerator DepleteShield(){
        while(shield > 0) {
            shield -= DepleteRateSh;
            if(shield < 0) shield = 0;
            shieldBar.SetStatus(shield);
            shieldPercent = (float)shield / (float)maxShield;
            shieldMask.localScale = new Vector3(shieldPercent*0.4f, shieldPercent*0.4f, 1f);
            yield return new WaitForSeconds(.1f);
        }
    }

    private IEnumerator ComboTracker(int moveNum, float time = 0)
    {
        AddToCombo(moveNum, time);
        lastMoveTime = Time.time;
        yield return new WaitForSeconds(2f);
        Debug.Log("Passing over combo");
        MainManager.Instance.TakeCombo(combo);
    }

    public void PromptComboRoutine(int mN, float time = 0)
    {
        if (cTracker != null) {StopCoroutine(cTracker);}
        else {MainManager.Instance.eHealthInstance = MainManager.InstanceEC.currentHealth;}
        cTracker = StartCoroutine(ComboTracker(mN));
    }

    public void CheckComboRoutine(int mN, float time = 0)
    {
        if (cTracker != null)
        {  
            StopCoroutine(cTracker);
            cTracker = StartCoroutine(ComboTracker(mN));
        }
    }

    public void AddToCombo(int moveNum, float time)
    {
        if (combo.Count == 0){lastMoveTime = Time.time;
        MainManager.Instance.eHealthInstance = MainManager.InstanceEC.currentHealth;}
        float currentMoveTime = Time.time;
        float timeDiff = currentMoveTime - lastMoveTime;
        if (moveNum == 0) //Light Atk
        {
            if (timeDiff <= 0.2 + 1/attackRateL)combo.Add("L");
            else {combo.Add(string.Format("{0:0.0}", timeDiff-1/attackRateL)); combo.Add("L");}
        }
        if (moveNum == 1) //Heavy Atk
        {
            if (timeDiff <= 0.2 + 1/attackRateH)combo.Add("H");
            else {combo.Add(string.Format("{0:0.0}", timeDiff-1/attackRateH)); combo.Add("H");}
        }
        if (moveNum == 2) //Dash Toward
        {
            if (timeDiff <= 0.2 + 1/move.dashRate)combo.Add("DT");
            else {combo.Add(string.Format("{0:0.0}", timeDiff-1/move.dashRate)); combo.Add("DT");}
        }
        if (moveNum == 3) //Dash Away
        {
            if (timeDiff <= 0.2 + 1/move.dashRate)combo.Add("DA");
            else {combo.Add(string.Format("{0:0.0}", timeDiff-1/move.dashRate)); combo.Add("DA");}
        }
        if(moveNum == 4) //Shield
        {
            if (timeDiff <= 0.2 + time)combo.Add("S"+string.Format("{0:0.0}", time));
            else{ combo.Add(string.Format("{0:0.0}", timeDiff-time));
                combo.Add(string.Format("S"+"{0:0.0}", time));}
        }
        if(moveNum == 5) //Jump
        {
            if (timeDiff <= 0.2)combo.Add("J");
            else {combo.Add(string.Format("{0:0.0}", timeDiff)); combo.Add("J");}
        }
    }
}


