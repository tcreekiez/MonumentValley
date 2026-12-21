using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class level_attrib : MonoBehaviour
{
    public int mapx = 10, mapy = 10, mapz = 10;
    show_inform inform;
    [HideInInspector]
    public bool win = false;
    void Start()
    {
        inform = transform.Find("inform_p").GetComponent<show_inform>();
    }
    void Update()
    {
        if (win)
        {
            inform.Show();
        }
    }
}
