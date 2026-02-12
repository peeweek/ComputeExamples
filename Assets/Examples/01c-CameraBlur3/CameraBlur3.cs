using UnityEngine;
using UnityEngine.VFX.Utility;

[ExecuteAlways]
public class CameraBlur3 : MonoBehaviour
{
    public enum BlurType
    {
        NonSeparable = 0,
        Separable = 1,
    }

    public BlurType BlurAlgorithm = BlurType.NonSeparable;

    public MeshRenderer MeshRenderer;
    public RenderTexture CameraTexture;
    public ComputeShader BlurCompute;

    public ExposedProperty MaterialBaseMap = "_BaseMap";

    private RenderTexture m_blurredTexture;

    private void OnEnable()
    {
        this.m_blurredTexture = new RenderTexture(
            CameraTexture.width, CameraTexture.height, 0, 
            RenderTextureFormat.ARGBHalf, 
            RenderTextureReadWrite.Linear 
            );

        this.m_blurredTexture.enableRandomWrite = true;
        this.m_blurredTexture.Create();
    }

    private void OnDisable()
    {
        this.m_blurredTexture.Release();
    }

    private void LateUpdate()
    {
        Debug.Assert(CameraTexture != null);
        Debug.Assert(BlurCompute != null);
        Debug.Assert(MeshRenderer != null);

        int numthreadsX = CameraTexture.width / 4; 
        int numthreadsY = CameraTexture.height / 4;

        int kernel_id = (int)this.BlurAlgorithm;

        this.BlurCompute.SetTexture(kernel_id, "CameraTexture", this.CameraTexture);
        this.BlurCompute.SetTexture(kernel_id, "Result", this.m_blurredTexture);

        this.BlurCompute.SetInt("TextureWidth", this.CameraTexture.width);
        this.BlurCompute.SetInt("TextureHeight", this.CameraTexture.height);

        this.BlurCompute.Dispatch(kernel_id, numthreadsX, numthreadsY, 1);

        this.MeshRenderer.sharedMaterial.SetTexture(MaterialBaseMap, m_blurredTexture);

    }
}
