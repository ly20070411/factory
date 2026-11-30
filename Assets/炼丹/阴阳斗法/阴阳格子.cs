using UnityEngine;

/// <summary>九宫丹炉中的一格长方体，负责显示自己的阴阳属性。</summary>
[DisallowMultipleComponent]
public class 阴阳格子 : MonoBehaviour
{
    public int 序号;

    public MeshRenderer 渲染器;

    static readonly int 自发光编号 = Shader.PropertyToID("_EmissionColor");
    MaterialPropertyBlock 属性块;

    void Awake()
    {
        if (渲染器 == null) 渲染器 = GetComponent<MeshRenderer>();
    }

    public void 显示(阴阳属性 值, Material 材质, Color 自发光色)
    {
        if (渲染器 == null) 渲染器 = GetComponent<MeshRenderer>();
        if (渲染器 == null) return;

        if (材质 != null) 渲染器.sharedMaterial = 材质;

        if (属性块 == null) 属性块 = new MaterialPropertyBlock();
        渲染器.GetPropertyBlock(属性块);
        属性块.SetColor(自发光编号, 自发光色);
        渲染器.SetPropertyBlock(属性块);
    }
}
