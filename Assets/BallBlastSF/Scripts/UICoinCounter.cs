using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICoinCounter : MonoBehaviour
{
    public static UICoinCounter counter;
    [HideInInspector] public int counterCoin ;
    [SerializeField] private Text textCoin;
    [SerializeField] private LevelState state;
    [SerializeField] private Button restart;
    [SerializeField] private Button nextevel;


    private void Awake()
    {
        restart.onClick.AddListener(Save);
        nextevel.onClick.AddListener(Save);
        state.Passed.AddListener(Save);
        state.Defeat.AddListener(Save);
        if (counter != null) { Destroy(gameObject); return; }
        counter = this;
        Load();
    }

    private void OnDestroy()
    {
        state.Passed.RemoveListener(Save);
        state.Defeat.RemoveListener(Save);

        restart.onClick.RemoveListener(Save);
        nextevel.onClick.RemoveListener(Save);
    }

    private void Update()
    {
        textCoin.text = counterCoin.ToString();
    }

    public void Save()
    {
        PlayerPrefs.SetInt("counterCoin:Counter", counterCoin); 
    }
    public void Load()
    {
        counterCoin = PlayerPrefs.GetInt("counterCoin:Counter", 0);
    }
}
