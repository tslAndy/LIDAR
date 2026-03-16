using System;
using Random = UnityEngine.Random;
using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleRaycaster : MonoBehaviour
{
    public VfxCreator vfx;
    public LineRenderer lineRenderer;

    public Transform cameraTrs, rayOrigin;
    public LayerMask layer;
    public int samplesCount;
    public float angle;

    private bool _raycastFlag;

    public void Update()
    {
        lineRenderer.SetPosition(0, rayOrigin.position);
        lineRenderer.SetPosition(1, rayOrigin.position);

        if (!_raycastFlag)
            return;

        for (int i = 0; i < samplesCount; i++)
            Raycast();
    }

    private void OnFire(InputValue val) => _raycastFlag = val.isPressed;

    private void Raycast()
    {
        float ang_x = (Random.value - 0.5f) * angle;
        float ang_y = (Random.value - 0.5f) * angle;

        Quaternion rot_x = Quaternion.AngleAxis(ang_x, cameraTrs.right);
        Quaternion rot_y = Quaternion.AngleAxis(ang_y, cameraTrs.up);

        Vector3 direction = rot_x * rot_y * cameraTrs.forward;

        if (!Physics.Raycast(new Ray(rayOrigin.position, direction), out RaycastHit hit, 100.0f, layer))
            return;

        vfx.AddPosition(hit.point);
        lineRenderer.SetPosition(1, hit.point);
    }
}
