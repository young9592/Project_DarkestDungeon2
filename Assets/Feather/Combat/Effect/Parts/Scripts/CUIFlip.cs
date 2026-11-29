using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Graphic))]
public class CUIFlip : BaseMeshEffect
{
    public bool flipX = false;
    public bool flipY = false;

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || (!flipX && !flipY)) return;

        UIVertex vertex = new UIVertex();
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);

        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref vertex, i);
            min = Vector2.Min(min, vertex.uv0);
            max = Vector2.Max(max, vertex.uv0);
        }

        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref vertex, i);
            Vector2 uv = vertex.uv0;
            if (flipX) uv.x = max.x - (uv.x - min.x);
            if (flipY) uv.y = max.y - (uv.y - min.y);
            vertex.uv0 = uv;
            vh.SetUIVertex(vertex, i);
        }
    }

    protected override void OnValidate()
    {
        base.OnValidate();
        if (graphic != null) graphic.SetVerticesDirty();
    }
}