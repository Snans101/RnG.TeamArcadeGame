using UnityEngine;


public class HealthTrackers : MonoBehaviour
{
    public int maxHPOne = 100;
    public int maxHPTwo = 100;
   
    public int maxTreeH = 500;

    public float HPOne;
    public float HPTwo;
    
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MaxHealthAllP();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void MaxHealthAllP()
    {
        HPOne = maxHPOne;
        HPTwo = maxHPTwo;
        
        
    }

    
}
