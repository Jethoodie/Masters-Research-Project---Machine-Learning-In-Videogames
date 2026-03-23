using UnityEngine;

public class HeavyHitbox : MonoBehaviour
{
    public PlayerCombat pCombat;
    public EnemyCombat eCombat;
    bool hasHit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Collider2D>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void enableMe(bool enablement){
        GetComponent<Collider2D>().enabled = enablement;
        if (enablement){hasHit = false;}
    }

    private void OnTriggerEnter2D(Collider2D enemy)
    {
        GetComponent<Collider2D>().enabled = false;
        Debug.Log("HIT");
        if (!hasHit){
            hasHit = true;
            pCombat.TakeDamage(eCombat.HeavyDmg, true);
            }
        
    }
}
