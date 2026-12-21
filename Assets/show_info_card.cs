using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class show_info_card : MonoBehaviour
{
    public GameObject circle;
    public GameObject pos;
    public GameObject info_card;
    private Camera cam;
    private GameObject cloned_circle;
    private GameObject cloned_card;
    private GameObject screen;
    private GameObject player;
    private Vector3 s_pos, cpos;
    private bool shown = false;

    const float card_width = 0.5f;
    // Start is called before the first frame update
    void init()
    {
        cam=pos.transform.parent.parent.Find("color_camera").GetComponent<Camera>();
        screen = GameObject.FindGameObjectWithTag("screen");
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(shown)
        {
            player.GetComponent<player_move>().is_moving = false;
            Vector3 d;
            if (cpos.x / 1000f - 0.96f > 0)
               d  = Vector3.Lerp(cloned_card.transform.position, new Vector3(s_pos.x - (cpos.x / 1000f - 0.96f - card_width), s_pos.y + cpos.y / 1000f - 0.54f, -58.3f), Time.deltaTime * 2)-cloned_card.transform.position;
            else
                d = Vector3.Lerp(cloned_card.transform.position, new Vector3(s_pos.x - (cpos.x / 1000f - 0.96f + card_width), s_pos.y + cpos.y / 1000f - 0.54f, -58.3f), Time.deltaTime * 2)-cloned_card.transform.position;
            cloned_card.transform.position += d;
            if(Input.GetMouseButtonDown(0)&&d.magnitude<0.001f)
            {
                Destroy(cloned_circle);
                Destroy(cloned_card);
                shown = false;
            }
        }
    }
    public void show()
    {
        init();
        shown = true;
        cpos = cam.WorldToScreenPoint(pos.transform.position);
        s_pos = screen.transform.position;
        cloned_circle = Instantiate(circle, new Vector3(s_pos.x-( cpos.x / 1000f - 0.96f), s_pos.y + cpos.y / 1000f - 0.54f, -58.3f), Quaternion.Euler(0, 0, 0));
        if(cpos.x / 1000f - 0.96f>0)
            cloned_card = Instantiate(info_card, new Vector3(s_pos.x - (cpos.x / 1000f - 0.96f - card_width- 1.92f), s_pos.y + cpos.y / 1000f - 0.54f, -58.3f), Quaternion.Euler(90,0,0));
        else
            cloned_card = Instantiate(info_card, new Vector3(s_pos.x - (cpos.x / 1000f - 0.96f + card_width+1.92f), s_pos.y + cpos.y / 1000f - 0.54f, -58.3f), Quaternion.Euler(90, 0, 0));
    }
}
