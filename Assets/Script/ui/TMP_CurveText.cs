using UnityEngine;
using TMPro;

/// <summary>
/// Làm cong chữ TMP + tự thêm Outline
/// Gắn vào TextMeshPro (UGUI hoặc 3D)
/// Chỉnh strength và outline trong Inspector.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(TMP_Text))]
public class TMP_CurveWithOutline : MonoBehaviour
{
    [Header("Curve Settings")]
    public float curveStrength = 20f;   // độ cong chữ

    [Header("Outline Settings")]
    [Range(0f, 1f)]
    public float outlineWidth = 0.2f;
    public Color outlineColor = Color.black;

    TMP_Text tmp;
    Mesh mesh;
    Vector3[] vertices;

    void Awake()
    {
        tmp = GetComponent<TMP_Text>();
        ApplyOutline();
    }

    void OnValidate()
    {
        ApplyOutline();
    }

    void Update()
    {
        if (tmp == null) return;

        tmp.ForceMeshUpdate();
        mesh = tmp.mesh;
        vertices = mesh.vertices;

        int count = vertices.Length;

        for (int i = 0; i < count; i++)
        {
            Vector3 v = vertices[i];

            // Cong theo parabol y = k * x^2
            float x = v.x / tmp.fontSize;
            v.y += Mathf.Pow(x, 2) * curveStrength;

            vertices[i] = v;
        }

        mesh.vertices = vertices;
        tmp.canvasRenderer.SetMesh(mesh);
    }

    private void ApplyOutline()
    {
        if (tmp == null) return;
        Material mat = tmp.fontSharedMaterial;

        // Outline width + color
        mat.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineWidth);
        mat.SetColor(ShaderUtilities.ID_OutlineColor, outlineColor);
    }
}
