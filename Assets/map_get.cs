/*这个脚本是给part用的，地图的坐标以part的坐标系为准。（叫map的空物体仅仅是充当旋转操作的目标）
 * 起名的时候没想这么多，本来只想在这里写读取地图数组的功能，不过到头来还是不习惯c#的多文件编程，
 * 就把涉及地图数组的代码都放在了这里，有"点"乱。（实际上整个项目的代码都是紧密结合在一起的，几乎没体现出来面向对象的特点awa）
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class map_get : MonoBehaviour
{
    // Start is called before the first frame update
    [HideInInspector]
    public GameObject[,,] map;//3d地图数组
    GameObject map_f;
    void Start()
    {
        map_f=transform.Find("map").gameObject;
        level_attrib lev=transform.parent.GetComponent<level_attrib>();
        map=new GameObject[lev.mapx,lev.mapy,lev.mapz];
        scan_map();
    }

    // Update is called once per frame
    void Update()
    {
        //for (int x = 0; x < map.GetLength(0); ++x)
        //    for (int y = 0; y < map.GetLength(1); ++y)
        //        for (int z = 0; z < map.GetLength(2); ++z)
        //        {
        //            if (map[x, y, z] != null)
        //                map[x,y,z].transform.position+=new Vector3(0.05f,0,0);
        //        }
    }
    public void set_order_zero()//把所有方块的order置空
    {
        for (int x = 0; x < map.GetLength(0); ++x)
            for (int y = 0; y < map.GetLength(1); ++y)
                for (int z = 0; z < map.GetLength(2); ++z)
                {
                    if (map[x, y, z] != null)
                        map[x, y, z].GetComponent<new_attrib>().order = 0;
                }
    }
    public void scan_map()//扫描地图，读取方块，写入数组
    {
        for (int x = 0; x < map.GetLength(0); ++x)
            for (int y = 0; y < map.GetLength(1); ++y)
                for (int z = 0; z < map.GetLength(2); ++z)
                {
                    if (map[x, y, z] != null)
                        map[x, y, z] = null;
                }
        for (int i=0;i<map_f.transform.childCount;++i)
        {
            GameObject obj=map_f.transform.GetChild(i).gameObject;
            if (obj.CompareTag("block"))//目前的可踩踏方块都带有block标签
            {
                Vector3 pos=transform.InverseTransformPoint(obj.transform.position);
                map[(int)(pos.x + 0.5), (int)(pos.y + 0.5), (int)(pos.z + 0.5)] = obj;
            }
        }
    }
}
