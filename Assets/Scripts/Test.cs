using UnityEngine;

public class Test : MonoBehaviour
{
    public VfxCreator vfx;

    private float time;

    private void Update()
    {
        time += Time.deltaTime;

        if (time < 0.5f)
            return;

        float x = Random.value * 50.0f;
        float y = Random.value * 50.0f;
        float z = Random.value * 50.0f;

        vfx.AddPosition(new Vector3(x, y, z));
    }

}
