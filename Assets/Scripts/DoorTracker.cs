using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class DoorTracker : MonoBehaviour
{
    public int maxDoorH = 150;
    public float DoorH;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MaxHealthAll();
    }

    // Update is called once per frame
    void Update()
    {
        if (DoorH < 1)
        {
            //Destory game object 
        }

    }
    void MaxHealthAll()
    {
        DoorH = maxDoorH;
    }
}
