using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColourOfStone : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRend;

     public void ColorDefinition(int rand)
    {
        switch (rand)
        {
            case 0:
                spriteRend.color = new Color(190.0f / 255.0f, 80.0f / 255.0f, 80.0f / 255.0f);
                return;
            case 1:
                spriteRend.color = new Color(190.0f / 255.0f, 80.0f / 255.0f, 172.0f / 255.0f);
                return;
            case 2:
                spriteRend.color = new Color(80.0f / 255.0f, 91.0f / 255.0f, 190.0f / 255.0f);
                return;
            case 3:
                spriteRend.color = new Color(80.0f / 255.0f, 182.0f / 255.0f, 190.0f / 255.0f);
                return;
            case 4:
                spriteRend.color = new Color(80.0f / 255.0f, 190.0f / 255.0f, 104.0f / 255.0f);
                return;
            case 5:
                spriteRend.color = new Color(190.0f / 255.0f, 186.0f / 255.0f, 80.0f / 255.0f);
                return;
        }
    }


}
