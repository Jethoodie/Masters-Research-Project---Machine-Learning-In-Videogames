using UnityEngine;
using System.Collections;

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
    int currentHealth;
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

    private Coroutine rechargeS;
    private Coroutine rechargeSh;
    private Coroutine depleteSh;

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
                depleteSh = StartCoroutine(DepleteShield());
            }
        }
        if ((isShielded == true) && (Input.GetKeyUp(KeyCode.S))){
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


    public void LightAttack()
    {

        if (stamina >= 1){
        
        nextAttackTime = Time.time + 1f / attackRateL;


        if (!move.isDashing && StaminaCheck(5)) {
        nextAttackTime = Time.time + 1f / attackRateL;

        animator.SetTrigger("LightAttack");}

        }

    }

    public void HeavyAttack()
    {
        if (stamina >= 1){

        nextAttackTime = Time.time + 1f / attackRateH;

        if (!move.isDashing && StaminaCheck(15)) {
        nextAttackTime = Time.time + 1f / attackRateH;

        animator.SetTrigger("HeavyAttack");}
        }


    }

    public void PickAttack(int isH)
    {
        if (isH == 1) {onHit(attackPointH, attackSizeH, HeavyDmg, true );}
        else {onHit(attackPoint, attackSize, LightDmg, false);}
    }

    public void onHit(Transform point, Vector2 size, int dmg, bool isH){

        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(point.position, size, 0f, enemyLayers);

        foreach(Collider2D enemy in hitEnemies){
            Debug.Log("We hit" + enemy.name);
            enemy.GetComponent<EnemyCombat>().TakeDamage(dmg, isH);
        }
    }

    void OnDrawGizmosSelected(){
        Gizmos.DrawWireCube(attackPoint.position, attackSize);
        Gizmos.DrawWireCube(attackPointH.position, attackSizeH);
    }

    public void TakeDamage(int damage, bool isHeavy){

        if (isShielded == false){
            currentHealth -= damage;
            healthBar.SetStatus(currentHealth);

            if(currentHealth <= 0){Die();}
        }
        else if (isShielded == true && isHeavy){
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


    void Die(){
        Debug.Log("Player Dead");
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
}


