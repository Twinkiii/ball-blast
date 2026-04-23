using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(StoneMovement))]
public class Stone : Destructible
{
    public enum Size
    {
        Small,
        Normal,
        Big,
        Huge
    }
    [SerializeField] private Size size;
    [SerializeField] private Stone stoneObject;
    [SerializeField] private float spawnUpForce;
    

    [SerializeField][Range(1, 101)] private int coinProbability;
    [SerializeField][Range(1, 101)] private int defCoinProbability;
    [SerializeField][Range(1, 101)] private int frozenCoinProbability;
    [SerializeField] private Coin coinPrefab;
    [SerializeField] private DefCoin defCoinPrefab;
    [SerializeField] private FrozenCoin frozenCoinPrefab;

    private bool isFirtTime;


    private float repaymentByZ = 0.000001f;
    

    private StoneMovement movement;

    
    private void Awake()
    {
        movement = GetComponent<StoneMovement>();
        Die.AddListener(OnStoneDestroyed);
        SetSize(size);
    }

    private void OnDestroy()
    {
        
        Die.RemoveListener(OnStoneDestroyed);
    }
    private void OnStoneDestroyed()
    {
        if (isFirtTime == false)
        {
            if (size != Size.Small) { SpawnStones(); }
            Stone stone = gameObject.GetComponent<Stone>();
            SingletonBonusReaction.reaction.allStones.Remove(stone);
            Destroy(gameObject);

            UIProgresBar.singleton.stoneDeadCounter++;




            if (Random.Range(0, 101) <= coinProbability) { Coin coin = Instantiate(coinPrefab, transform.position, new Quaternion(0, 0, 0, 0)); }

            if (Random.Range(0, 101) <= defCoinProbability ) { DefCoin defCoin = Instantiate(defCoinPrefab, transform.position, new Quaternion(0, 0, 0, 0)); }

            if (Random.Range(0, 101) <= frozenCoinProbability) { FrozenCoin frozenCoin = Instantiate(frozenCoinPrefab, transform.position, new Quaternion(0, 0, 0, 0)); }

            isFirtTime = true;
        }
    }

    private void SpawnStones()
    {
        for (int i = 0; i < 2; i++)
        {
            Stone stone = Instantiate(stoneObject, transform.position, Quaternion.identity);

            SingletonBonusReaction.reaction.allStones.Add(stone);
            stone.SetSize(size - 1);

            stone.transform.Translate(0, 0, repaymentByZ);

            repaymentByZ += 0.000001f;

            stone.maxHitPoints = Mathf.Clamp(maxHitPoints / 2, 1, maxHitPoints);
            stone.movement.AddVerticalVelocity(spawnUpForce);
            stone.movement.SetHorizontalDirection((i % 2 * 2) - 1);

            UIProgresBar.singleton.stoneCounter++;

        }
    }

    public void SetSize(Size size)
    {
        if (size < 0) return;
        transform.localScale = GetVectorFromSize(size);
        this.size = size;
    }

    private Vector3 GetVectorFromSize(Size size)
    {
        if(size == Size.Huge) return new Vector3(1, 1, 1);
        if(size == Size.Big) return new Vector3(0.75f, 0.75f, 0.75f);
        if(size == Size.Normal) return new Vector3(0.6f, 0.6f, 0.6f);
        if(size == Size.Small) return new Vector3(0.4f, 0.4f, 0.4f);
        return Vector3.one;
    }

}
