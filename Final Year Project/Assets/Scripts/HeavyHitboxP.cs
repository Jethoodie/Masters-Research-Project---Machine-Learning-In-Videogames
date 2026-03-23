using UnityEngine;

public class HeavyHitboxP : MonoBehaviour
{
    public PlayerCombat pCombat;
    public EnemyCombat eCombat;
    bool hasHit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Collider2D>().enabled = false;
        //GetComponent<SpriteRenderer>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void enableMe(bool enablement){
        GetComponent<Collider2D>().enabled = enablement;
        //GetComponent<SpriteRenderer>().enabled = enablement;
        if (enablement){hasHit = false;}
        if (!enablement){MainManager.Instance.blocksLanded++;}
    }

    private void OnTriggerEnter2D(Collider2D enemy)
    {
        GetComponent<Collider2D>().enabled = false;
        //GetComponent<SpriteRenderer>().enabled = false;
        //Debug.Log(enemy);
        if (!hasHit){
            hasHit = true;
            eCombat.TakeDamage(pCombat.HeavyDmg, true);
            }
        
    }
}
