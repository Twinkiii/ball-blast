using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class LevelState : MonoBehaviour
{
    [SerializeField] private Coach coach;
    [SerializeField] private StoneSpawner spawner;
    

    
    [HideInInspector]public UnityEvent Passed;
    [HideInInspector]public UnityEvent Defeat;

    [Header("Lose State")]
    public GameObject loseText;
    public MonoBehaviour coachMov;
    public MonoBehaviour spawnerEna;
    public GameObject buttonRestart;

    [Space(5)]
    [Header("Win State")]
    public GameObject winText;
    public GameObject buttonNextLevel;

    private float timer;
    private bool chekPassed;
    private bool isAcrive;

    private void Awake()
    {
        spawner.Completed.AddListener(OnSpawnCompleted);
        coach.CollisionStone.AddListener(OnCartCollisionStone);

        Defeat.AddListener(LoseState);
        Passed.AddListener(WinState);

        isAcrive = false;
    }

    private void OnDestroy()
    {
        spawner.Completed.RemoveListener(OnSpawnCompleted);
        coach.CollisionStone.RemoveListener(OnCartCollisionStone);

        Defeat.RemoveListener(LoseState);
        Passed.RemoveListener(WinState);
    }

    private void OnCartCollisionStone()
    {
        Defeat.Invoke();
    }

    private void OnSpawnCompleted()
    {
        chekPassed = true;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > 0.5f)
        {
            if (chekPassed == true)
            {
                if (FindObjectsOfType<Stone>().Length == 0 && isAcrive == false)
                {
                    isAcrive = true;
                    Passed.Invoke();
                }
            }
            timer = 0;
        }

        
    }

    private void LoseState() 
    {
        loseText.SetActive(true);
        coachMov.enabled = false;
        spawnerEna.enabled = false;
        buttonRestart.SetActive(true);
    }

    private void WinState()
    {
        winText.SetActive(true);
        coachMov.enabled = false;
        buttonNextLevel.SetActive(true);
    }

}
