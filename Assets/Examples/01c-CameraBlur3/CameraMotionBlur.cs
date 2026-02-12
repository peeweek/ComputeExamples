using UnityEngine;
using UnityEngine.VFX.Utility;

[ExecuteAlways]
public class CameraMotionBlur : MonoBehaviour
{

    public MeshRenderer MeshRenderer;
    public RenderTexture CameraTexture;
    public ComputeShader BlurCompute;

    public ExposedProperty MaterialBaseMap = "_BaseMap";

    [Range(0f, 1f)]
    public float MotionBlurIntensity = 1.0f;

    private RenderTexture m_blurredTexture;
    private RenderTexture m_blurredTexture2;

    private bool flip;
    private bool init;


    private void OnEnable()
    {
        m_blurredTexture = CreateRenderTexture(CameraTexture.width, CameraTexture.height);
        m_blurredTexture2 = CreateRenderTexture(CameraTexture.width, CameraTexture.height);
        flip = false;
        init = false;
    }

    RenderTexture CreateRenderTexture(int width, int height)
    {
        RenderTexture rt = new RenderTexture(
            CameraTexture.width, CameraTexture.height, 0,
            RenderTextureFormat.ARGBHalf,
            RenderTextureReadWrite.Linear
            );

        rt.enableRandomWrite = true;
        rt.Create();
        return rt;
    }

    private void OnDisable()
    {
        this.m_blurredTexture.Release();
        this.m_blurredTexture2.Release();
    }

    private void LateUpdate()
    {
        if (Time.frameCount == 0) // At the first frame camera is not init so its contents is garbage
            return;

        Debug.Assert(CameraTexture != null);
        Debug.Assert(BlurCompute != null);
        Debug.Assert(MeshRenderer != null);

        int numthreadsX = CameraTexture.width / 4;
        int numthreadsY = CameraTexture.height / 4;

        int kernel_id = 0;

        if(!init)
        {
            Graphics.Blit(CameraTexture, m_blurredTexture);
            Graphics.Blit(CameraTexture, m_blurredTexture2);
            init = true;
        }


        flip = !flip;

        this.BlurCompute.SetTexture(kernel_id, "CameraTexture", this.CameraTexture);

        this.BlurCompute.SetTexture(kernel_id, "InputBlurred",  flip? this.m_blurredTexture2 : this.m_blurredTexture);
        this.BlurCompute.SetTexture(kernel_id, "Result",        flip? this.m_blurredTexture : this.m_blurredTexture2);

        this.BlurCompute.SetInt("TextureWidth", this.CameraTexture.width);
        this.BlurCompute.SetInt("TextureHeight", this.CameraTexture.height);

        this.BlurCompute.SetFloat("motionBlurIntensity", this.MotionBlurIntensity);

        this.BlurCompute.Dispatch(kernel_id, numthreadsX, numthreadsY, 1);

        this.MeshRenderer.sharedMaterial.SetTexture(MaterialBaseMap, flip ? this.m_blurredTexture : this.m_blurredTexture2);

    }
}
