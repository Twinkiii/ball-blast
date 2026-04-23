using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    protected Vector3 movementTarget;
    [SerializeField]private float movementTargetY;
    [SerializeField]private float speed;

    
    protected void Start()
    {
        movementTarget = new Vector3(transform.position.x, movementTargetY, transform.position.z);
    }
    protected virtual void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, movementTarget, speed * Time.deltaTime);
    }

    protected virtual void  OnTriggerEnter2D(Collider2D collision)
    {
        Coach coach = collision.transform.root.GetComponent<Coach>();
        if (coach != null) { Destroy(gameObject); UICoinCounter.counter.counterCoin++; }
    }
}
