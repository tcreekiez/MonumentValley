using DirecN;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
public class player_move : MonoBehaviour
{
    public direc player_direc = direc.Y;//玩家上方向，还在测试中，且目前只支持x,y,z三个方向,不支持负方向
    Vector3[] track;//储存路径
    Vector3 s_pos;//新跨入维度第一个方块的边缘坐标（全局）
    GameObject s_block;//当人物移动跨维度时，用这个储存新跨入维度的第一个方块，当前移动不再
    [HideInInspector]
    public bool is_moving;//顾名思义，是否正在移动
    [HideInInspector]
    public bool ani_moving;//用于动画
    [HideInInspector]
    public GameObject[] parts;//储存所有部件（即维度，part1,part2这些），public是为了让外部脚本（rotate）调用
    [HideInInspector]
    public int part_n;//玩家所处维度索引
    map_get[] map_obj;//每个part的map_get组件，索引和parts[]相同
    GameObject level;//存储关卡空物体，用于获取关卡信息（目前只有地图大小）


    bool have_found_track;

    // Start is called before the first frame update
    void Start()//变量初始化
    {
        level = transform.parent.parent.parent.gameObject;
        GameObject part=transform.parent.parent.gameObject;
        map_obj = new map_get[level.transform.childCount];
        int part_num = 0;
        for (int i = 0, j = 0; i < level.transform.childCount; ++i, ++j)
        {
            GameObject obj = level.transform.GetChild(i).gameObject;
            if (obj.name.Contains("part"))
                ++part_num;
        }
        parts = new GameObject[part_num];
        for(int i = 0,j=0;i<level.transform.childCount;++i,++j)//遍历子级，保存所有part
        {
            GameObject obj=level.transform.GetChild(i).gameObject;
            if(obj.name.Contains("part"))
            {
                if (obj == part)
                    part_n = j;
                parts[j] = obj;
                map_obj[j]=obj.GetComponent<map_get>();
            }
            else
            {
                --j;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (ani_moving)
            GetComponent<Animator>().SetBool("moving", true);
        else
        {
            if(get_stepped().GetComponent<target>() != null)
            {
                if (level.GetComponent<level_attrib>().win == false)
                    GameObject.FindGameObjectWithTag("screen").GetComponent<play_sound>().play_win();
                level.GetComponent<level_attrib>().win = true;
            }
            else if(get_stepped().GetComponent<button>())
            {
                get_stepped().GetComponent<button>().stepped = true;
            }
                GetComponent<Animator>().SetBool("moving", false);
        }
        if (Input.GetMouseButtonDown(0))//选取要移动到的方块
        {
            GameObject block = choose_block();
            if (block != null)//选取到了有效方块
            {
                m_n = 0;
                is_moving = false;
                s_block = null;

                set_order(block, get_stepped());//设置路径顺序，详情请看函数定义处注释
            }
        }
        if(is_moving)
        {
            moving();
        }
        else
        {
            create_track();
        }
    }
    GameObject choose_block()//返回鼠标所处位置方块
    {
        GameObject temp=null;
        for (int i = 0; i < parts.Length; i++)
        {
            Camera cam = parts[i].transform.Find("color_camera").GetComponent<Camera>();
            //Debug.Log(parts[i].transform.Find("color_camera").name);
            Vector2 mousePosition = Input.mousePosition;
            Vector3 worldPosition = cam.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, cam.nearClipPlane));
            Vector3 rayOrigin = worldPosition;
            Vector3 rayDirection = cam.transform.forward;
            RaycastHit hit;
            if (Physics.Raycast(rayOrigin, rayDirection, out hit))
            {
                GameObject obj = hit.collider.gameObject;
                if (obj.CompareTag("block"))
                {
                    Debug.Log("方块被点击:"+obj.name);
                    if (temp == null || temp.GetComponent<new_attrib>().Depth < obj.GetComponent<new_attrib>().Depth)
                    {
                        temp = obj;
                    }
                }
            }
        }
        return temp;
    }
    //获取脚下方块
    GameObject get_stepped()
    {
        Vector3 vec = parts[part_n].transform.InverseTransformPoint(transform.TransformPoint(new(0, -.5f, 0)));
        return map_obj[part_n].map[(int)(vec.x + .5f), (int)(vec.y + .5f), (int)(vec.z + .5f)];
    }
    //设置玩家行走路径顺序，具体来说设置的是new_attrib里的order变量。
    //具体算法过程就是从目的地开始向周围方块搜索，逐个赋值order（目的地为1，然后递归调用逐级递增）最后搜索到玩家位置时就停止。
    //于是玩家只需要向order减小的方向走即可（这是个很直观，很原始的寻路手段，由于跨维度本身的复杂性，就先不换更高级的方法了）
    //下面这个函数是update中调用的，是启动函数，实际用来递归的函数在下面。
    void set_order(GameObject start,GameObject target)
    {
        have_found_track = false;
        for (int a = 0; a < parts.Length; ++a)
            parts[a].GetComponent<map_get>().set_order_zero();
        uint i = 1;
        set_order(start, target, i);

    }
    //获取指定坐标最上层的方块，所有维度坐标统一，返回的是所有维度中Depth最大的方块
    GameObject get_block(int x, int y, int z)
    {
        int xx = level.GetComponent<level_attrib>().mapx;
        int yy = level.GetComponent<level_attrib>().mapy;
        int zz = level.GetComponent<level_attrib>().mapz;//这些是地图大小
        int min = 0;//储存地图大小和方块坐标差的最小值
        if (xx - x > yy - y)
            min = yy - y;
        else
            min = xx - x;
        if (min > zz - z)
            min = zz - z;
        int tx = x + min - 1,//索引从0开始，减一才能在索引范围内
        ty = y + min - 1,
        tz = z + min - 1;
        GameObject temp = null;
        for (int i = 0; i < parts.Length; ++i)//每个维度搜一遍
        {
            x = tx;
            y = ty;
            z = tz;
            while ((x + 1) * (y + 1) * (z + 1) != 0)
            {
                if (map_obj[i].map[x, y, z] != null)
                {
                    if (temp == null || temp.GetComponent<new_attrib>().Depth < map_obj[i].map[x, y, z].GetComponent<new_attrib>().Depth)//取每个维度最上层，再取depth最大的
                        temp = map_obj[i].map[x, y, z];
                    break;
                }
                --x;
                --y;
                --z;//相机所处位置是part坐标系下三个轴的正方向，所以沿对角方向向下遍历
            }
        }
        return temp;
    }
    //这是上面那个的重载函数，功能基本相同，就是多输出个维度索引
    GameObject get_block(int x, int y, int z,ref int n)
    {
        int xx = level.GetComponent<level_attrib>().mapx;
        int yy = level.GetComponent<level_attrib>().mapy;
        int zz = level.GetComponent<level_attrib>().mapz;
        int min = 0;
        if (xx - x > yy - y)
            min = yy - y;
        else
            min = xx - x;
        if (min > zz - z)
            min = zz - z;
        int tx = x + min - 1,
        ty = y + min - 1,
        tz = z + min - 1;
        GameObject temp = null;
        for (int i = 0; i < parts.Length; ++i)
        {
            x = tx;
            y = ty;
            z = tz;
            while ((x + 1) * (y + 1) * (z + 1) != 0)
            {
                if (map_obj[i].map[x, y, z] != null)
                {
                    if (temp == null || temp.GetComponent<new_attrib>().Depth < map_obj[i].map[x, y, z].GetComponent<new_attrib>().Depth)
                    {
                        temp = map_obj[i].map[x, y, z];
                        n = i;
                    }
                    break;
                }
                --x;
                --y;
                --z;
            }
        }
        return temp;
    }
    //这是上面那个set_order的重载函数，是用来递归的。
    void set_order(GameObject start, GameObject target,uint i)
    {
        if (have_found_track==true||start.GetComponent<new_attrib>().order != 0)
            return;
        start.GetComponent<new_attrib>().order = i;
        ++i;
        if (start != target)
        {
            Vector3 vec3 = start.transform.parent.parent.transform.InverseTransformPoint(start.transform.position);//没检查范围，以后再说吧
            GameObject temp_b;
            if (player_direc != direc.X)
            {
                temp_b = get_block((int)(vec3.x + .5f + 1), (int)(vec3.y + .5f), (int)(vec3.z + .5f));
                if (temp_b != null && (temp_b.transform.parent == start.transform.parent ?
                    temp_b == temp_b.transform.parent.parent.GetComponent<map_get>().map[(int)(vec3.x + .5f + 1), (int)(vec3.y + .5f), (int)(vec3.z + .5f)] ://懒得封装了，先复制六份
                    temp_b.GetComponent<new_attrib>().Depth > start.GetComponent<new_attrib>().Depth))
                    set_order(temp_b, target, i);
                temp_b = get_block((int)(vec3.x + .5f - 1), (int)(vec3.y + .5f), (int)(vec3.z + .5f));
                if (temp_b != null && (temp_b.transform.parent == start.transform.parent ?
                    temp_b == temp_b.transform.parent.parent.GetComponent<map_get>().map[(int)(vec3.x + .5f - 1), (int)(vec3.y + .5f), (int)(vec3.z + .5f)] :
                    temp_b.GetComponent<new_attrib>().Depth < start.GetComponent<new_attrib>().Depth))
                    set_order(temp_b, target, i);
            }

            if (player_direc != direc.Y)
            {
                temp_b = get_block((int)(vec3.x + .5f), (int)(vec3.y + .5f + 1), (int)(vec3.z + .5f));
                if (temp_b != null && (temp_b.transform.parent == start.transform.parent ?
                    temp_b == temp_b.transform.parent.parent.GetComponent<map_get>().map[(int)(vec3.x + .5f), (int)(vec3.y + .5f + 1), (int)(vec3.z + .5f)] :
                    temp_b.GetComponent<new_attrib>().Depth > start.GetComponent<new_attrib>().Depth))
                    set_order(temp_b, target, i);
                temp_b = get_block((int)(vec3.x + .5f), (int)(vec3.y + .5f - 1), (int)(vec3.z + .5f));
                if (temp_b != null && (temp_b.transform.parent == start.transform.parent ?
                    temp_b == temp_b.transform.parent.parent.GetComponent<map_get>().map[(int)(vec3.x + .5f), (int)(vec3.y + .5f - 1), (int)(vec3.z + .5f)] :
                    temp_b.GetComponent<new_attrib>().Depth < start.GetComponent<new_attrib>().Depth))
                    set_order(temp_b, target, i);
            }

            if (player_direc != direc.Z)
            {
                temp_b = get_block((int)(vec3.x + .5f), (int)(vec3.y + .5f), (int)(vec3.z + .5f + 1));
                if (temp_b != null && (temp_b.transform.parent == start.transform.parent ?
                    temp_b == temp_b.transform.parent.parent.GetComponent<map_get>().map[(int)(vec3.x + .5f), (int)(vec3.y + .5f), (int)(vec3.z + .5f + 1)] :
                    temp_b.GetComponent<new_attrib>().Depth > start.GetComponent<new_attrib>().Depth))
                    set_order(temp_b, target, i);
                temp_b = get_block((int)(vec3.x + .5f), (int)(vec3.y + .5f), (int)(vec3.z + .5f - 1));
                if (temp_b != null && (temp_b.transform.parent == start.transform.parent ?
                    temp_b == temp_b.transform.parent.parent.GetComponent<map_get>().map[(int)(vec3.x + .5f), (int)(vec3.y + .5f), (int)(vec3.z + .5f - 1)] :
                    temp_b.GetComponent<new_attrib>().Depth < start.GetComponent<new_attrib>().Depth))
                    set_order(temp_b, target, i);
            }
        }
        else
            have_found_track = true;
    }
    void to_part(GameObject block)//改变玩家维度
    {
        transform.parent = block.transform.parent;
        for(int i=0;i<parts.Length;++i)//搜索新维度的索引
        {
            if (parts[i].transform==transform.parent.parent)
            {
                part_n = i;
                break;
            }
        }
    }
    int move_n;
    void create_track()//基于order生成当前维度路径（人物单次移动经过几个维度就调用几次）
    {
        if(have_found_track)
        {
            GameObject block;
            if(s_block!=null)//不为空说明跨维度了
            {
                transform.position = s_pos;
                block = s_block;
                to_part(block);
            }
            else
            {
                block=get_stepped();//未跨维度就以脚下为起点
            }
            GameObject temp_b;
            uint temp_o = block.GetComponent<new_attrib>().order;
            track = new Vector3[temp_o+1];
            //track[0] = transform.position;
            int point_i=0;

            while (true)
            {
                if (block.GetComponent<new_attrib>().order > 1)//未到达目标点
                {
                    Vector3 vec3 = block.transform.parent.parent.InverseTransformPoint(block.transform.position);
                    int temp_n = 0;
                    if (player_direc != direc.X)
                    {
                        temp_b = get_block((int)(vec3.x + .5f + 1), (int)(vec3.y + .5f), (int)(vec3.z + .5f), ref temp_n);
                        if (temp_b != null && temp_b.GetComponent<new_attrib>().order >0&& temp_b.GetComponent<new_attrib>().order < temp_o)
                        {
                            temp_o = temp_b.GetComponent<new_attrib>().order;
                            if (part_n == temp_n) // 未跨维度
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + temp_b.transform.position;
                                block = temp_b;
                                ++point_i;
                                continue;
                            }
                            else//跨维度
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0.499f, 0, 0) + block.transform.position;//路径终点设置为该维度最后一个方块边缘
                                move_n = point_i;
                                s_block = temp_b;
                                s_pos = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(-0.499f, 0, 0) + temp_b.transform.position;//保存新维度第一个方块的边缘坐标作为下一次create_track调用的起点
                                break;
                            }
                        }
                        temp_b = get_block((int)(vec3.x + .5f - 1), (int)(vec3.y + .5f), (int)(vec3.z + .5f), ref temp_n);
                        if (temp_b != null && temp_b.GetComponent<new_attrib>().order > 0 && temp_b.GetComponent<new_attrib>().order < temp_o)
                        {
                            temp_o = temp_b.GetComponent<new_attrib>().order;
                            if (part_n == temp_n) // 未跨维度
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + temp_b.transform.position;
                                block = temp_b;
                                ++point_i;
                                continue;
                            }
                            else
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(-0.499f, 0, 0) + block.transform.position;
                                move_n = point_i;
                                s_block = temp_b;
                                s_pos = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0.499f, 0, 0) + temp_b.transform.position;
                                break;
                            }
                        }
                    }

                    if (player_direc != direc.Y)
                    {
                        temp_b = get_block((int)(vec3.x + .5f), (int)(vec3.y + .5f + 1), (int)(vec3.z + .5f), ref temp_n);
                        if (temp_b != null && temp_b.GetComponent<new_attrib>().order > 0 && temp_b.GetComponent<new_attrib>().order < temp_o)
                        {
                            temp_o = temp_b.GetComponent<new_attrib>().order;
                            if (part_n == temp_n) // 未跨维度
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + temp_b.transform.position;
                                block = temp_b;
                                ++point_i;
                                continue;
                            }
                            else
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0, 0.499f, 0) + block.transform.position;
                                move_n = point_i;
                                s_block = temp_b;
                                s_pos = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0, -0.499f, 0) + temp_b.transform.position;
                                break;
                            }
                        }
                        temp_b = get_block((int)(vec3.x + .5f), (int)(vec3.y + .5f - 1), (int)(vec3.z + .5f), ref temp_n);
                        if (temp_b != null && temp_b.GetComponent<new_attrib>().order > 0 && temp_b.GetComponent<new_attrib>().order < temp_o)
                        {
                            temp_o = temp_b.GetComponent<new_attrib>().order;
                            if (part_n == temp_n) // 未跨维度
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + temp_b.transform.position;
                                block = temp_b;
                                ++point_i;
                                continue;
                            }
                            else
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0, -0.499f, 0) + block.transform.position;
                                move_n = point_i;
                                s_block = temp_b;
                                s_pos = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0, 0.499f, 0) + temp_b.transform.position;
                                break;
                            }
                        }
                    }

                    if (player_direc != direc.Z)
                    {
                        temp_b = get_block((int)(vec3.x + .5f), (int)(vec3.y + .5f), (int)(vec3.z + .5f + 1), ref temp_n);
                        if (temp_b != null && temp_b.GetComponent<new_attrib>().order > 0 && temp_b.GetComponent<new_attrib>().order < temp_o)
                        {
                            temp_o = temp_b.GetComponent<new_attrib>().order;
                            if (part_n == temp_n) // 未跨维度
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + temp_b.transform.position;
                                block = temp_b;
                                ++point_i;
                                continue;
                            }
                            else
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0, 0, 0.499f) + block.transform.position;
                                move_n = point_i;
                                s_block = temp_b;
                                s_pos = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0, 0, -0.499f) + temp_b.transform.position;
                                break;
                            }
                        }
                        temp_b = get_block((int)(vec3.x + .5f), (int)(vec3.y + .5f), (int)(vec3.z + .5f - 1), ref temp_n);
                        if (temp_b != null && temp_b.GetComponent<new_attrib>().order > 0 && temp_b.GetComponent<new_attrib>().order < temp_o)
                        {
                            temp_o = temp_b.GetComponent<new_attrib>().order;
                            if (part_n == temp_n) // 未跨维度
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + temp_b.transform.position;
                                block = temp_b;
                                ++point_i;
                                continue;
                            }
                            else
                            {
                                track[point_i] = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0, 0, -0.499f) + block.transform.position;
                                move_n = point_i;
                                s_block = temp_b;
                                s_pos = transform.TransformDirection(new(0, 0.5f, 0)) + parts[part_n].transform.TransformDirection(0, 0, 0.499f) + temp_b.transform.position;
                                break;
                            }
                        }
                    }

                }
                else//到达
                {
                    move_n = point_i;
                    track[move_n] = transform.TransformDirection(new(0, 0.5f, 0)) + block.transform.position;
                    s_block = null;
                    have_found_track = false;
                    break;
                }
            }
            is_moving = true;
            ani_moving=true;
        }
    }

    uint m_n = 0;
    //用于移动玩家的函数
    void moving()
    {
        Vector3 direction = track[m_n] - transform.position;
        if(player_direc==direc.Y)
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        else if(player_direc==direc.X)
            transform.rotation = Quaternion.LookRotation(direction, Vector3.right);
        transform.Translate(5f * Time.deltaTime * Vector3.forward);//向前移动
        transform.GetChild(0).GetComponent<new_attrib>().Depth = get_stepped().GetComponent<new_attrib>().Depth;//玩家经过维度交界处时会发生闪烁，暂时没什么好的解决办法，将玩家模型下端变窄可以缓解这一情况
        if (Vector3.Distance(track[m_n], transform.position) < 0.15f)//以到达当前点，切换成下一个点
            ++m_n;
        if (m_n > move_n)//移动到了track的最后一个点
        {
            is_moving = false;
            if(!have_found_track)
                ani_moving = false;
            m_n = 0;
        }
    }
}
