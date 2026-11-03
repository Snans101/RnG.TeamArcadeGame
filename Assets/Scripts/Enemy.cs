using UnityEngine;

public class Enemy : MonoBehaviour
{
    private GameObject target;
    public float speed;
    void Start()
    {
        target = GameObject.Find("Target");
    }
    void Update()
    {
        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, step);
    }
}
