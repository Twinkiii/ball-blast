using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SingletonBonusReaction : MonoBehaviour
{
    public static SingletonBonusReaction reaction;

    [HideInInspector]public bool defBonusIsActive;
    [HideInInspector]public bool frozenBonusIsActive;

    private float timer;
    [SerializeField]private float defBonusRate;

    private float timerFrozen;
    [SerializeField] private float frozenBonusRate;

    [HideInInspector] public List <Stone> allStones= new List <Stone>();


    private void Awake()
    {
        if (reaction != null) { Destroy(gameObject); return; }
        reaction = this;
    }

    private void Update()
    {
        if (defBonusIsActive == true)
        {
            timer += Time.deltaTime;
            if(timer >= defBonusRate)
            {
                defBonusIsActive = false;
                timer = 0f;
            }
        }

        if (frozenBonusIsActive == true)
        {
            timerFrozen += Time.deltaTime;
            if (timerFrozen >= frozenBonusRate)
            {
                frozenBonusIsActive = false;
                timerFrozen = 0f;
            }
        }

    }

    private void FrozenStone()
    {
        for (int i = 0; i < allStones.Count; i++)
        {

        }
    }
}
