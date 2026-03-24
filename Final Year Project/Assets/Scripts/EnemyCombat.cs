using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using Unity.Behavior;

public class EnemyCombat : MonoBehaviour
{
    public BehaviorGraphAgent bAgent;
    bool botActive = true;

    public Animator animator;
    public Transform attackPoint;
    public Transform attackPointH;
    public LayerMask enemyLayers;
    public EnemyMove move;
    public Vector2 attackSize = new Vector2(1.5f, 0.8f);
    public Vector2 attackSizeH = new Vector2(1.5f, 0.8f);
    public int eMaxHealth = 100;
    public int currentHealth;
    public int HeavyDmg = 20;
    public int LightDmg = 7;
    public float attackRateL = 2f;
    public float attackRateH = 1f;
    float nextAttackTime = 0f;
    public StatusBar healthBar;
    public int maxStamina = 100;
    public int chargeRate = 2;
    int stamina;
    public int maxShield = 100;
    public int chargeRateSh = 2;
    public bool isShielded = false;
    public int DepleteRateSh = 2;
    int shield;
    float shieldPercent;
    float nextShieldTime = 0f;
    public StatusBar staminaBar;
    public StatusBar shieldBar;
    public Transform shieldMask;
    public HeavyHitbox hHitbox;

    private Coroutine rechargeS;
    private Coroutine rechargeSh;
    private Coroutine depleteSh;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        if(MainManager.Instance != null && !MainManager.Instance.botState){
            bAgent.enabled = false;
            Debug.Log("Agent Disabled");
            botActive = false;}
        MainManager.InstanceEC = this;
        currentHealth = eMaxHealth;
        healthBar.SetMaxStatus(eMaxHealth);
        stamina = maxStamina;
        staminaBar.SetMaxStatus(maxStamina);
        shield = maxShield;
        shieldBar.SetMaxStatus(maxShield);
        shieldMask.GetComponent<Renderer>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!botActive){
        if (Time.time >= nextAttackTime){
            if (Input.GetKeyDown(KeyCode.U)){LightAttack();
                nextAttackTime = Time.time + 1f / attackRateL;}}
            if (Input.GetKeyDown(KeyCode.O)){HeavyAttack();
                nextAttackTime = Time.time + 1f / attackRateH;}

        //SHield Calculations

        if (Time.time >= nextShieldTime && shield > 0){
            if (Input.GetKeyDown(KeyCode.K)){
                if (rechargeSh != null) StopCoroutine(rechargeSh);
                isShielded = true;
                //Debug.Log("SHIELDED");
                //Debug.Log(Input.GetKeyDown(KeyCode.S));
                shieldMask.GetComponent<Renderer>().enabled = true;
                depleteSh = StartCoroutine(DepleteShield());
            }
        }
        if ((isShielded == true) && (Input.GetKeyUp(KeyCode.K))){
            isShielded = false;
            //Debug.Log("DESHIELDED");
            if (depleteSh != null) StopCoroutine(depleteSh);
            rechargeSh = StartCoroutine(RechargeShield(0f));
            shieldMask.GetComponent<Renderer>().enabled = false;

        }
        else if (isShielded == true && shield == 0){
            isShielded = false;
            //Debug.Log("DESHIELDED");
            if (depleteSh != null) StopCoroutine(depleteSh);
            rechargeSh = StartCoroutine(RechargeShield(1f));
            shieldMask.GetComponent<Renderer>().enabled = false;
        }
        }
    }

    public void botShieldEnable(bool enableS){
        if (enableS){
            if (rechargeSh != null) StopCoroutine(rechargeSh);
                isShielded = true;
                //Debug.Log("SHIELDED");
                //Debug.Log(Input.GetKeyDown(KeyCode.S));
                shieldMask.GetComponent<Renderer>().enabled = true;
                depleteSh = StartCoroutine(DepleteShield());}
        else if (shield != 0) {
            isShielded = false;
            //Debug.Log("DESHIELDED");
            if (depleteSh != null) StopCoroutine(depleteSh);
            rechargeSh = StartCoroutine(RechargeShield(0f));
            shieldMask.GetComponent<Renderer>().enabled = false;
        }
    }

            

        //if (OnHitHeavy == true) {onHit(attackPointH, attackSizeH, HeavyDmg, true ); OnHitHeavy = false;}
        //if (OnHitLight == true) {onHit(attackPoint, attackSize, LightDmg, false); OnHitLight = false;}

    public void PickAttack(int isH)
    {
        //if (isH == 1) {onHit(attackPointH, attackSizeH, HeavyDmg, true );}
        if(isH == 1){hHitbox.enableMe(true);}
        else {onHit(attackPoint, attackSize, LightDmg, false);}
    }

    public void disableHitbox(){hHitbox.enableMe(false);}

    public void LightAttack()
    {
        
        if (!move.isDashing && StaminaCheck(5)){

        nextAttackTime = Time.time + 1f / attackRateL;


        animator.SetTrigger("LightAttackE");



        //Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(attackPoint.position, attackSize, 0f, enemyLayers);

        //foreach(Collider2D enemy in hitEnemies){
        //    Debug.Log("We hit " + enemy.name);
        //    enemy.GetComponent<PlayerCombat>().TakeDamage(LightDmg, false);
        //}
        }
    }

    public void HeavyAttack()
    {

        //if (stamina >= 1){
        if (!move.isDashing && StaminaCheck(15)) {
        nextAttackTime = Time.time + 1f / attackRateH;

        //stamina -= 15;
        //if (stamina < 0) stamina = 0;
        //staminaBar.SetStatus(stamina);

        animator.SetTrigger("HeavyAttackE");

        //if (rechargeS != null) StopCoroutine(rechargeS);
        //rechargeS = StartCoroutine(RechargeStamina());

        }

    }

    public void onHit(Transform point, Vector2 size, int dmg, bool isH){


        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(point.position, size, 0f, enemyLayers);

        foreach(Collider2D enemy in hitEnemies){
            //Debug.Log("We hit" + enemy.name);
            enemy.GetComponent<PlayerCombat>().TakeDamage(dmg, isH);
        }
    }



    void OnDrawGizmosSelected(){
        Gizmos.DrawWireCube(attackPoint.position, attackSize);
        Gizmos.DrawWireCube(attackPointH.position, attackSizeH);
    }

    public void TakeDamage(int damage, bool isHeavy){
        Debug.Log("HIT");
        if (isShielded == false){
            if (MainManager.Instance.inDef) MainManager.Instance.attacksLanded++;
            currentHealth -= damage;
            healthBar.SetStatus(currentHealth);

            if(currentHealth <= 0){Die();}
        }
        else if (isShielded == true && isHeavy){
            if (MainManager.Instance.inDef) MainManager.Instance.attacksLanded++;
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

    public int GetStamina(){return stamina;}

    void Die(){
        Debug.Log("Enemy Dead");
        if (MainManager.InstancePC.combo.Count >= 3){MainManager.Instance.TakeCombo(MainManager.InstancePC.combo);
        MainManager.InstancePC.combo = new List<string>{};}
        MainManager.Instance.RoundEnd(false);
    }

    //Enumerators for Shield and Stamina:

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
}


