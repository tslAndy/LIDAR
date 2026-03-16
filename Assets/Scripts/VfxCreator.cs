using System;
using UnityEngine;
using UnityEngine.VFX;

public class VfxCreator : MonoBehaviour
{
    public VisualEffect effectPrefab;
    public int resolution;

    private VisualEffect _curEffect;
    private Texture2D _curTexture;

    private bool _isDirty;
    private int _posInd;
    private Color[] _positions;

    private static readonly int ResolutionPropID = Shader.PropertyToID("Resolution");
    private static readonly int PositionsPropID = Shader.PropertyToID("Positions");

    private void Awake()
    {
        _positions = new Color[resolution * resolution];

        CreateEffect();
    }

    public void AddPosition(Vector3 position)
    {
        _isDirty = true;

        if (_posInd == resolution * resolution)
            CreateEffect();

        Vector3 pos = position - transform.position;
        _positions[_posInd++] = new Color(pos.x, pos.y, pos.z, 1.0f);
    }

    private void Update()
    {
        if (!_isDirty)
            return;

        _isDirty = false;

        _curTexture.SetPixels(_positions, 0);
        _curTexture.Apply();
        _curEffect.Reinit();
    }

    private void CreateEffect()
    {
        _curEffect = Instantiate(effectPrefab, transform);
        _curTexture = new Texture2D(resolution, resolution, TextureFormat.RGBAFloat, false);
        _curEffect.SetUInt(ResolutionPropID, (uint)resolution);
        _curEffect.SetTexture(PositionsPropID, _curTexture);

        _posInd = 0;
        Array.Fill(_positions, Color.clear, 0, _positions.Length);
        // Array.Clear(_positions, 0, _positions.Length);
    }

    private void OnDrawGizmos()
    {
        // for (int i = 0; i < _posInd; i++)
        // {
        //     Color col = _positions[i];
        //     Gizmos.DrawSphere(new Vector3(col.r, col.g, col.b), 0.1f);
        // }
    }
}
