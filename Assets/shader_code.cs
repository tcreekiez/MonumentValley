using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shader_code : MonoBehaviour
{
    public Material mat_d;
    public Material mat_c;
    public RenderTexture c_output;

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        Graphics.Blit(src, c_output, mat_c);//基于深度纹理和该相机读取的depth将color缓冲纹理叠加到最终纹理中
        Graphics.Blit(src, dest, mat_d);//将depth叠加到深度纹理中
    }
}
