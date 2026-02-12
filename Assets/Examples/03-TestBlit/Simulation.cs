using UnityEngine;
using static UnityEditor.PlayerSettings;

public class Simulation : MonoBehaviour
{
    public enum Resolution
    {
        _32 = 32,
        _64 = 64,
        _128 = 128,
    }

    public Transform PlayerTransform;
    public float StepSize = 0.5f; // Taille d'un texel du buffer de simulation
    public Resolution SimulationResolution = Resolution._32;
    public Vector3 previewOffset;

    public Transform PreviewQuadTransform;
    public MeshRenderer PreviewQuadMeshRenderer;

    public ComputeShader SimulationComputeShader;

    Vector3 previousPosition;

    RenderTexture buffer;
    RenderTexture buffer2;
    bool flip = false;

    private void OnEnable()
    {
        previousPosition = SnapPosition(PlayerTransform.position);
        this.buffer = CreateBuffer("Buffer 1");
        this.buffer2 = CreateBuffer("Buffer 2");
    }

    RenderTexture CreateBuffer(string name)
    {
        var buffer = new RenderTexture(
                    (int)SimulationResolution,
                    (int)SimulationResolution, 0,
                    RenderTextureFormat.RGHalf,
                    RenderTextureReadWrite.Linear);

        buffer.enableRandomWrite = true;
        buffer.name = name;
        buffer.Create();
        return buffer;
    }

    private void OnDisable()
    {
        this.buffer.Release();
    }

    Vector3 SnapPosition(Vector3 pos)
    {
        return new Vector3(pos.x - (pos.x % StepSize), pos.y, pos.z - (pos.z % StepSize));
    }


    Vector2 WorldToSim(Vector3 pos, Vector3 simulationCenter, float simulationSize)
    {
        pos =  (pos - simulationCenter) / simulationSize;
        return new Vector2(pos.x, pos.z);
    }    


    private void LateUpdate()
    {
        float scale = (int)SimulationResolution * StepSize;
        Vector3 pos = PlayerTransform.position;
        Vector3 snappedPosition = SnapPosition(pos);
        PreviewQuadTransform.position = snappedPosition + previewOffset;
        PreviewQuadTransform.localScale = new Vector3(scale, scale, scale);

        Vector2 texelOffset = new Vector2(
            (int)((snappedPosition.x - previousPosition.x) / StepSize), 
            (int)((snappedPosition.z - previousPosition.z) / StepSize)
            );

        int numX = (int)this.SimulationResolution / 8;

        SimulationComputeShader.SetInt("resolution", (int)SimulationResolution);
        Vector2 simpos = WorldToSim(pos, snappedPosition, scale);

        // Pass 1 : Injection + Fade Previous

        SimulationComputeShader.SetFloats("playerPosition", simpos.x, simpos.y);
        SimulationComputeShader.SetTexture(0, "Previous",  buffer);
        SimulationComputeShader.SetTexture(0, "Result", buffer2);

        SimulationComputeShader.Dispatch(0, numX, numX, 1);

        // Pass 2 : Offset

        SimulationComputeShader.SetFloats("offset", texelOffset.x, texelOffset.y);
        SimulationComputeShader.SetTexture(1, "Previous", buffer2);
        SimulationComputeShader.SetTexture(1, "Result", buffer);

        SimulationComputeShader.Dispatch(1, numX, numX, 1);

        PreviewQuadMeshRenderer.sharedMaterial.SetTexture("_BaseMap", buffer);

        previousPosition = snappedPosition;

        //flip = !flip;
    }

}
