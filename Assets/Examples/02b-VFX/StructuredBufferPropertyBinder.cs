using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

[VFXBinder("ISART/Structured Buffer")]
public class StructuredBufferPropertyBinder : VFXBinderBase
{
    [VFXPropertyBinding("UnityEngine.GraphicsBuffer")]
    public ExposedProperty BufferProperty = "Buffer";
    public int Count = 64;
    public int Stride = 16;

    private GraphicsBuffer _buffer;

    void CreateBuffer()
    {
        _buffer?.Release();
        _buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, this.Count, this.Stride);
        byte[] buffer = new byte[this.Count * this.Stride];
        _buffer.SetData(buffer);
    }

    protected override void OnEnable()
    {
        CreateBuffer();
    }

    protected override void OnDisable()
    {
        _buffer.Release();
    }

    public override bool IsValid(VisualEffect component)
    {
        return component.HasGraphicsBuffer(BufferProperty);
    }


    public override void UpdateBinding(VisualEffect component)
    {
        if (_buffer.count != Count || _buffer.stride != Stride)
        {
            CreateBuffer();
        }

        component.SetGraphicsBuffer(BufferProperty, _buffer);
    }
}
