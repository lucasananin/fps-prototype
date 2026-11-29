using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class TextureScroller : MonoBehaviour
{
    [Header("Scroll")]
    [Tooltip("Scroll speed in UV units per second (X = horizontal, Y = vertical).")]
    [SerializeField] private Vector2 scrollSpeed = new Vector2(0.1f, 0f);

    [Header("Target")]
    [Tooltip("Index of the material on the renderer to animate.")]
    [SerializeField] private int materialIndex = 0;

    // URP Lit uses _BaseMap for the albedo texture. Its _ST vector holds tiling (xy) and offset (zw).
    private static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");

    private Renderer _renderer;
    private MaterialPropertyBlock _block;
    private Vector2 _tiling;
    private Vector2 _offset;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _block = new MaterialPropertyBlock();

        // Read the tiling and offset already set on the material, so scrolling respects them.
        Material mat = _renderer.sharedMaterials[materialIndex];
        _tiling = mat.GetTextureScale("_BaseMap");
        _offset = mat.GetTextureOffset("_BaseMap");
    }

    private void Update()
    {
        _offset += scrollSpeed * Time.deltaTime;

        // Wrap to avoid float precision loss after long play sessions.
        _offset.x = Mathf.Repeat(_offset.x, 1f);
        _offset.y = Mathf.Repeat(_offset.y, 1f);

        _renderer.GetPropertyBlock(_block, materialIndex);
        _block.SetVector(BaseMapST, new Vector4(_tiling.x, _tiling.y, _offset.x, _offset.y));
        _renderer.SetPropertyBlock(_block, materialIndex);
    }
}