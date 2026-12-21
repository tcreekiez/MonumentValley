using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class rotate : MonoBehaviour
{
    Camera cam;
    GameObject player_o;
    bool pressed= false;
    public enum RotationType
    {
        X,
        Y, 
        Z
    }
    public RotationType rotation_type;
    public enum cstate//转轴状态
    {
        moving,//移动中（按住）
        stopped,//静止
        returning,//归位中
        free//刚松开，马上变成returning
    }
    public cstate state;
    GameObject parent_obj;//父级物体，即map
    GameObject part_obj;
    public float angle=0;
    float temp_angle=0;
    // Start is called before the first frame update
    void Start()
    {
        player_o = GameObject.FindWithTag("Player");
        if (player_o == null)
            Debug.Log("没有Player");
        parent_obj = transform.parent.gameObject;
        part_obj = parent_obj.transform.parent.gameObject;
        if (rotation_type == RotationType.X)
            parent_obj.transform.RotateAround(transform.position, Vector3.right, angle);
        else if (rotation_type == RotationType.Y)
            parent_obj.transform.RotateAround(transform.position, Vector3.up, angle);
        else if (rotation_type == RotationType.Z)
            parent_obj.transform.RotateAround(transform.position, Vector3.forward, angle);
        cam = parent_obj.transform.parent.Find("color_camera").GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player_o == null)
            return;
        player_move player_c = player_o.GetComponent<player_move>();
        if (Input.GetMouseButtonDown(0) && player_c.parts[player_c.part_n] != transform.parent.parent.gameObject/*玩家和物体处于同一维度，即玩家站在该部件上时禁止旋转*/)
        {
            Vector3 mousePosition = Input.mousePosition;
            Vector3 worldPosition = cam.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, cam.nearClipPlane));
            Vector3 rayOrigin = worldPosition;
            Vector3 rayDirection = cam.transform.forward;
            RaycastHit hit;
            if (Physics.Raycast(rayOrigin, rayDirection, out hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    Debug.Log("对象被点击");
                    pressed = true;

                }
            }
        }
        else if (player_c.ani_moving||(Input.GetMouseButtonUp(0) && pressed == true))
        {
            pressed = false;
            state = cstate.free;
        }
        if (pressed)
        {
            state=cstate.moving;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Confined;
            float rotation = Input.GetAxis("Mouse X");
            rotate_f(rotation);
            angle+=rotation;
        }
        else//我当时为啥没直接用else if?
        {
            if(state==cstate.free)
            {
                state = cstate.returning;
                angle = (float)Math.IEEERemainder(angle,360);
                temp_angle = angle;
                if (angle > 45 && angle < 135)
                    angle = 90;
                else if (angle <= 45 && angle >= -45)
                    angle = 0;
                else if (angle < -45 && angle > -135)
                    angle = -90;
                else if (temp_angle > 0)
                    angle = 180;
                else
                    angle = -180;
            }
            else if(state==cstate.returning)
            {
                rotate_f((angle - temp_angle) / 10);
                temp_angle += (angle - temp_angle) / 10;
                if (Math.Abs(angle - temp_angle) < 0.5)
                {
                    rotate_f(angle - temp_angle);
                    state = cstate.stopped;
                    part_obj.GetComponent<map_get>().scan_map();
                }
            }
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
    void rotate_f(float rotation)
    {
        if (rotation_type == RotationType.X)
            parent_obj.transform.RotateAround(transform.position, Vector3.right, rotation);
        else if (rotation_type == RotationType.Y)
            parent_obj.transform.RotateAround(transform.position, Vector3.up, rotation);
        else if (rotation_type == RotationType.Z)
            parent_obj.transform.RotateAround(transform.position, Vector3.forward, rotation);
    }
}


