using UnityEngine;


public class PlayerHealthTrackers : MonoBehaviour
{
    public int maxHP = 100;
  
    public int HP;
    public int Damage = 2;
    public EnemyHealthTracker EnemyHealth;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HP = maxHP;
    }

    // Update is called once per frame
    void Update()
    {
       if (HP <=0 )
        {
            
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            HP -= Damage; 
        }

    }
}
