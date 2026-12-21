using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class show_inform : MonoBehaviour
{
    public GameObject plane;
    public GameObject quit_button;
    private CanvasGroup canvas_group;
    private Vector3 target_s = new Vector3(0.192f, 1, 0.108f);
    Vector3 pos;
    // Start is called before the first frame update
    void Start()
    {
        transform.localScale = target_s * 30;
        pos = plane.transform.position + new Vector3(0.28f, 0, 0);
        canvas_group = quit_button.GetComponent<CanvasGroup>();
    }

    // Update is called once per frame
    public void Show()
    {
        if (transform.localScale.x > target_s.x)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, target_s, Time.deltaTime * 5);
        }
        if (transform.localScale.x < target_s.x * 3)
        {
            plane.transform.position = Vector3.Lerp(plane.transform.position, pos, Time.deltaTime * 1f);
            canvas_group.alpha = Mathf.Lerp(canvas_group.alpha, 1, Time.deltaTime * 1f);
        }
    }
    public void Hide()
    {
        
    }
}
