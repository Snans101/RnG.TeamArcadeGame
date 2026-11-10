using UnityEngine;


public class PlayerHealthTrackers : MonoBehaviour
{
    public int maxHP = 100;
  
    public float HPOne;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HPOne = maxHP;
    }

    // Update is called once per frame
    void Update()
    {
        if (HPOne < 1)
        {
            Destroy(gameObject);
        }
    }

  
        
   

    
}
