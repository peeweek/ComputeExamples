using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

[VFXBinder("ISART/Multi Sphere")]
public class MultiSpherePropertyBinder : VFXBinderBase
{
    public SphereCollider[] spheres;

    [VFXPropertyBinding("System.Int32")]
    public ExposedProperty sphereCountProperty = "SphereCount";

    [VFXPropertyBinding("UnityEngine.GraphicsBuffer")]
    public ExposedProperty sphereBufferProperty = "SphereBuffer";


    private GraphicsBuffer _buffer;
    private float[] _bufferData;

    const int MAX_COUNT = 64;

    protected override void OnEnable()
    {
        _buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, MAX_COUNT, 4 * sizeof(float));
        _bufferData = new float[MAX_COUNT * 4];
    }

    protected override void OnDisable()
    {
        _buffer.Release();
    }


    bool IsValidSphereList()
    {
        if (spheres == null || spheres.Length == 0 || spheres.Length > MAX_COUNT)
            return false;

        foreach (var sphere in spheres)
            if (sphere == null)
                return false;

        return true;
    }

    public override bool IsValid(VisualEffect component)
    {
        return component.HasInt(sphereCountProperty) && component.HasGraphicsBuffer(sphereBufferProperty) && IsValidSphereList();
    }


    public override void UpdateBinding(VisualEffect component)
    {
        int i = 0;

        // Fill the buffer with spheres
        foreach (var sphere in spheres)
        {
            Transform t = sphere.transform;
            Vector3 pos = t.position;
            float r = sphere.radius * t.localScale.x;
            this._bufferData[i * 4] = pos.x;
            this._bufferData[i * 4 + 1] = pos.y;
            this._bufferData[i * 4 + 2] = pos.z;
            this._bufferData[i * 4 + 3] = r;
            i++;
        }

        this._buffer.SetData(this._bufferData);

        // (re)Sets the uniforms
        component.SetInt(sphereCountProperty, spheres.Length);
        component.SetGraphicsBuffer(sphereBufferProperty, _buffer);
    }
}
