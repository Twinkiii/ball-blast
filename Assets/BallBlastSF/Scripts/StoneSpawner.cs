using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class StoneSpawner : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private Stone stonePrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnRate;


    [SerializeField] private LevelState state;


    [Header("Balance")]
    [SerializeField] private int amount;
    [SerializeField] private Turret turret;
    [SerializeField] [Range(0.0f, 1.0f)] private float minHitpointsPercentage;
    [SerializeField] private float maxHitpointsRate;

    private int currentLevel = 1;



    private float repaymentByZ = 0.000001f;

    [Space(10)] public UnityEvent Completed;


    
    

    private float timer;
    private float amountSpawned;
    private int stoneMaxHitpoints;
    private int stoneMinHitpoints;

    public int CurrentLevel => currentLevel;

    private void Awake()
    {
        Load();
        state.Passed.AddListener(Save);
    }

    private void OnDestroy()
    {
        state.Passed.RemoveListener(Save);
    }

    private void Start()
    {
        int damagePerSecond = (int) ( (turret.Damage * turret.ProjectileAmount) * (1 / turret.FireRate) );

        stoneMaxHitpoints = (int) (damagePerSecond * maxHitpointsRate);
        stoneMinHitpoints = (int) (stoneMaxHitpoints * minHitpointsPercentage);

        timer = spawnRate;

        
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            Spawn();
            

            timer = 0;
        }
        
        
        if(amountSpawned == amount + currentLevel)
        {
            enabled = false;
            Completed.Invoke();
        }
    }

    private void Spawn()
    {
        Stone stone = Instantiate(stonePrefab, spawnPoints[Random.Range(0, spawnPoints.Length)].position, Quaternion.identity);

        SingletonBonusReaction.reaction.allStones.Add(stone);

        stone.transform.Translate (0, 0, repaymentByZ);
        repaymentByZ += 0.000001f;

        ColourOfStone colour = stone.GetComponent<ColourOfStone>();
        colour.ColorDefinition (Random.Range(0, 6));

        stone.SetSize((Stone.Size)Random.Range(1, 4));
        stone.maxHitPoints = Random.Range(stoneMinHitpoints, stoneMaxHitpoints + 1);

        UIProgresBar.singleton.stoneCounter++;

        amountSpawned++;
    }

    private void Save()
    {
        currentLevel += 1;
        PlayerPrefs.SetInt("LevelProgres:CurrentLevell", currentLevel);
    }

    private void Load()
    {
        currentLevel = PlayerPrefs.GetInt("LevelProgres:CurrentLevell", 1);
    }



}
