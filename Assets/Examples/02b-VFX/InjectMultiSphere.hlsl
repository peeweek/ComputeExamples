void MultiSphereInject(inout VFXAttributes attributes, in RWStructuredBuffer<float4> buffer, in RWStructuredBuffer<uint> gridbuffer, in uint3 gridsize, in float3 volumesize)
{
    int id = attributes.particleId;
    buffer[id] = float4(attributes.position, attributes.size * 0.5);
}

uint vol2idx(uint3 pos, uint3 size)
{
    return pos.x + (pos.y * size.y) + (pos.z * size.y * size.z);
}

uint pos2cell(float3 pos, uint3 gridsize, float3 volumesize)
{
    float3 npos = saturate((pos / volumesize) + 0.5);
    return vol2idx(uint3(floor(npos) * gridsize), gridsize);
}

