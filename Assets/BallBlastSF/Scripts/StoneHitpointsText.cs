using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StoneHitpointsText : MonoBehaviour
{
    [SerializeField] private Text hitpointText;

    private Destructible destructible;

    private void Awake()
    {
        destructible = GetComponent<Destructible>();

        destructible.CangeHitPoints.AddListener(OnChangeHitpoint);
    }

    private void OnDestroy()
    {
        destructible.CangeHitPoints.RemoveListener(OnChangeHitpoint);
    }

    private void OnChangeHitpoint()
    {
        int hitPoints = destructible.GetHitPoints();

        if (hitPoints >= 1000)
            hitpointText.text = hitPoints / 1000 + "K";
        else
            hitpointText.text = hitPoints.ToString();
    }
    
}
