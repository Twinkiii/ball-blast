using UnityEngine;
using UnityEngine.Events;
public class Destructible : MonoBehaviour
{
    private int hitPoints;
    
    public int maxHitPoints;

    [HideInInspector] public UnityEvent Die;
    [HideInInspector] public UnityEvent CangeHitPoints;

    private bool isDie;



    public void Start()
    {
        hitPoints = maxHitPoints;
        CangeHitPoints.Invoke();

    }
    public void ApplyDamage(int damage)
    {
        hitPoints -= damage;
        CangeHitPoints.Invoke();

        if (hitPoints <= 0)
        {
            hitPoints = 0;

            Die.Invoke();

        }
    }
    public void Kill() 
    {
        if (isDie == true) return;
        hitPoints = 0;
        CangeHitPoints.Invoke();
        isDie = true;

        Die.Invoke();
    }

    public int GetHitPoints()
    {
        return hitPoints;
    }
    
}
