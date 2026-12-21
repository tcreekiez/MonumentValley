using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class button1 : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject obj;

    private bool b = true;
    private bool played = false;
    private float height=0;
    private button bu;
    const float up = 30;
    void Start()
    {
        bu=GetComponent<button>();
    }
    void Update()
    {
        if(bu.stepped&&!played)
        {
            GameObject.FindGameObjectWithTag("screen").GetComponent<play_sound>().play_button();
            played = true;
        }
        if(bu.stepped&&b)
        {
            obj.GetComponent<show>().Show();
            obj.transform.localPosition += new Vector3(0, (up - height) * 0.05f>0.5?0.5f:(up - height) * 0.05f, 0);
            height += (up - height) * 0.05f > .5 ? .5f : (up - height) * 0.05f;
            if(up -height<0.01)
            {
                obj.transform.localPosition += new Vector3(0, up - height, 0);
                b = false;
                obj.transform.parent.GetComponent<map_get>().scan_map();
                GetComponent<info_wall>().show();
            }
        }
    }
}
