using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIProgresBar : MonoBehaviour
{
    [SerializeField] private StoneSpawner spawner;
    [SerializeField] private Text currentLevel;
    [SerializeField] private Text nextLevel;
    [SerializeField] private Stone stone;
    [SerializeField] private Image fill;


    private float fillAmountStep;


    public static UIProgresBar singleton;

    [HideInInspector] public int stoneCounter;
    [HideInInspector] public int stoneDeadCounter;

    private void Awake()
    {
        if (singleton != null) { Destroy(gameObject); return; }
        singleton = this;
        
    }


    private void Start()
    {
        currentLevel.text = spawner.CurrentLevel.ToString();
        nextLevel.text = (spawner.CurrentLevel + 1).ToString();
        fill.fillAmount = 0;
    }

    private void Update()
    {

        


        if (stoneCounter > 0)
        {
            fillAmountStep =  1 / (float)(stoneCounter);

            fill.fillAmount = (float)(fillAmountStep * stoneDeadCounter);



            
        }
    }
}
