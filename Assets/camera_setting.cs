using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camera_setting : MonoBehaviour
{
    public Camera main_c;
    public Camera depth_c;
    public Material main_mat;
    public GameObject obj;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void OnPreRender()
    {
        Camera cam = Camera.current;
        
        if(cam==depth_c)
        {
            for (int i = 0; i < obj.transform.childCount; i++)
            {
                GameObject temp = obj.transform.GetChild(i).gameObject;
                if (temp.CompareTag("Player"))
                    temp = temp.transform.GetChild(0).gameObject;
                else if (temp.CompareTag("no_depth"))
                    continue;
                Material[] t_mat = temp.GetComponent<Renderer>().materials;
                for(int j=0;j<t_mat.Length;++j)
                    t_mat[j] = temp.GetComponent<new_attrib>().depth_m;
                temp.GetComponent<Renderer>().materials = t_mat;
            }
        }
        else if(cam==main_c)
        {
            for (int i = 0; i < obj.transform.childCount; i++)
            {
                GameObject temp = obj.transform.GetChild(i).gameObject;
                if (temp.CompareTag("Player"))
                    temp = temp.transform.GetChild(0).gameObject;
                else if(temp.CompareTag("no_depth"))
                    continue;
                temp.GetComponent<Renderer>().materials = temp.GetComponent<new_attrib>().main_m;
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
