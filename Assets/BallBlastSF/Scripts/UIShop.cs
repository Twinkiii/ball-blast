using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIShop : MonoBehaviour
{
    [SerializeField] private Turret turret;
    [SerializeField] private Button buyProjectile;
    [SerializeField] private Button buyDamage;
    [SerializeField] private Button buyRateShoot;
    [SerializeField] private GameObject messageNotEnoughMoney;
    [SerializeField] private GameObject ShopButtons;
    [SerializeField] private LevelState levelState;

    [Space(10)]
    [Header("Price")]
    [SerializeField] private int priceOfProjectile;
    [SerializeField] private int priceOfDamage;
    [SerializeField] private int priceOfShootRate;

    [Space(10)]
    [Header("Text")]
    [SerializeField] private Text textCoastOfProjectile;
    [SerializeField] private Text textCoastOfDamage;
    [SerializeField] private Text textCoastOfShootRate;



    private float timer;
    [SerializeField]private float messageRate;

    private void Awake()
    {
        textCoastOfProjectile.text = priceOfProjectile.ToString();
        textCoastOfDamage.text = priceOfDamage.ToString();
        textCoastOfShootRate.text = priceOfShootRate.ToString();

        levelState.Passed.AddListener(SetAcrive);
        levelState.Defeat.AddListener(SetAcrive);
        buyProjectile.onClick.AddListener(BuyProjectile);

        buyDamage.onClick.AddListener(BuyDamage);
        buyRateShoot.onClick.AddListener(BuyRateShoot);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if(timer >= messageRate)
        {
            messageNotEnoughMoney.SetActive(false);
            timer = 0f;
        }
    }

    private void OnDestroy()
    {
        buyProjectile.onClick.RemoveListener(BuyProjectile);
        buyDamage.onClick.RemoveListener(BuyDamage);
        buyRateShoot.onClick.RemoveListener(BuyRateShoot);

        levelState.Passed.RemoveListener(SetAcrive);
        levelState.Defeat.RemoveListener(SetAcrive);
    }


    private void BuyProjectile()
    {
        if (UICoinCounter.counter.counterCoin >= priceOfProjectile)
        {
            UICoinCounter.counter.counterCoin -= priceOfProjectile;
            turret.projectileAmount += 1;
            timer++;
        }
        else { messageNotEnoughMoney.SetActive(true); timer = 0; }
    }

    private void BuyDamage()
    {
        if (UICoinCounter.counter.counterCoin >= priceOfDamage)
        {
            UICoinCounter.counter.counterCoin -= priceOfDamage;
            turret.damage += 1;
        }
        else { messageNotEnoughMoney.SetActive(true); timer = 0; }
    }

    private void BuyRateShoot()
    {
        if (UICoinCounter.counter.counterCoin >= priceOfShootRate)
        {
            UICoinCounter.counter.counterCoin -= priceOfShootRate;
            turret.fireRate -= 0.025f;
        }
        else { messageNotEnoughMoney.SetActive(true); timer = 0; }
    }
    

    private void SetAcrive()
    {
        ShopButtons.SetActive(true);
    }
}
