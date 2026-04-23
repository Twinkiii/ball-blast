using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoachControl : MonoBehaviour
{
    [SerializeField] private Coach coach;
    [SerializeField] private Turret turret;

    private void Update()
    {
        coach.SetMovementTarget(Camera.main.ScreenToWorldPoint(Input.mousePosition));

        if(Input.GetMouseButton(0) == true)
        {
            turret.Fire();
        }
    }
}
