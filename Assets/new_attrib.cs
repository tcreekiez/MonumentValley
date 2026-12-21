using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class new_attrib : MonoBehaviour
{
    public float Depth=0.3f;//越大图层越靠上（指不同维度之间，同维度下正常进行深度测试）,这里起名首字母大写是因为unity标准，
                            //不过后来其他变量就放弃了，我不习惯驼峰命名，改用下划线了，由于这个变量已经使用多次，就保留了原始名
    [HideInInspector]
    public Material[] main_m;//从材质克隆一个专属该物体的材质
    public Material depth_m;//从深度材质（depth_m）克隆一个专属该物体的材质，单独设置depth值
    //[HideInInspector]
    public uint order;//储存行走顺序，从起始点向目的地递减，目的地是1，0是set_order时被忽略的方块

    // Start is called before the first frame update
    void Start()
    {
        depth_m = new Material(depth_m);
        depth_m.SetFloat("_Depth", Depth);//单独设置深度
        main_m = GetComponent<Renderer>().materials;
    }

    // Update is called once per frame
    void Update()
    {
        depth_m.SetFloat("_Depth", Depth);//时刻更新深度
    }
}
