using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicDontDestroy : MonoBehaviour
{
    public static MusicDontDestroy music;

    private void Awake()
    {
        if (music != null)
        {
            Destroy(gameObject);
            return;
        }
        music = this;
        DontDestroyOnLoad(gameObject);

    }
}
