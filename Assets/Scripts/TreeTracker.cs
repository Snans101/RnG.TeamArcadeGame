using JetBrains.Annotations;
using UnityEngine;

public class TreeTracker : MonoBehaviour
{
    public int TreeHMax = 500;
    public float TreeH; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TreeH = TreeHMax; 
    }

    // Update is called once per frame
    void Update()
    {
        if (TreeH < 1)
        {
            Destroy(gameObject);
        }
    }

    public void takeDamage(int damage)
    {
        TreeH -= damage;
    }

}
