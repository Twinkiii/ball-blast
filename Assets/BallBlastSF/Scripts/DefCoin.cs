using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefCoin : Coin
{
   

    

    protected override void Update()
    {
        base.Update();
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        Coach coach = collision.transform.root.GetComponent<Coach>();
        if (coach != null) { Destroy(gameObject); SingletonBonusReaction.reaction.defBonusIsActive = true; }
    }
}

