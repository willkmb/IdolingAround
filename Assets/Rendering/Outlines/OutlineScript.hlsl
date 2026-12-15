struct ScharrOperators
{
    float3x3 x;
    float3x3 y;
};

ScharrOperators GetEdgeDetectionKernels()
{
    ScharrOperators kernels;
    kernels.x = float3x3(-3, -10, -3, 0, 0, 0, 3, 10, 3);
    kernels.y = float3x3(-3, 0, 3, -10, 0, 10, -3, 0, 3);
    return kernels;
}

void DepthBasedOutlines_float(float2 screenUV, float2 px, float fadeStart, float fadeEnd, out float outlines)
{
    outlines = 0;
#if defined(UNITY_DECLARE_DEPTH_TEXTURE_INCLUDED)
    ScharrOperators kernels = GetEdgeDetectionKernels();

    float gx = 0;
    float gy = 0;

    for (int i = -1; i <= 1; i++)
    {
        for (int j = -1; j <= 1; j++)
        {
            if (i == 0 && j == 0) continue;
            float2 offset = float2(i, j) * px;
            float d = SampleSceneDepth(screenUV + offset);
            gx += d * kernels.x[i + 1][j + 1];
            gy += d * kernels.y[i + 1][j + 1];
        }
    }

    float g = sqrt(gx * gx + gy * gy);

    // Convert raw depth to distance from the camera in world units
    float eyeDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
    float distanceFade = 1.0 - smoothstep(fadeStart, fadeEnd, eyeDepth);

    outlines = step(0.2, g) * distanceFade;
#endif
}

void NormalBasedOutlines_float(float2 ScreenUV, float2 px, float2 thresh, float fadeStart, float fadeEnd, out float outlines)
{
    outlines = 0;
#if defined(UNITY_DECLARE_NORMALS_TEXTURE_INCLUDED) && defined(UNITY_DECLARE_DEPTH_TEXTURE_INCLUDED)
    ScharrOperators kernels = GetEdgeDetectionKernels();
    float gx = 0;
    float gy = 0;
    float3 cn = SampleSceneNormals(ScreenUV);

    for (int i = -1; i <= 1; i++)
    {
        for (int j = -1; j <= 1; j++)
        {
            if (i == 0 && j == 0) continue;
            float2 offset = float2(i, j) * px;
            float3 n = SampleSceneNormals(ScreenUV + offset);
            float dp = dot(cn, n);
            gx += dp * kernels.x[i + 1][j + 1];
            gy += dp * kernels.y[i + 1][j + 1];
        }
    }

    float g = sqrt(gx * gx + gy * gy);

    float eyeDepth = LinearEyeDepth(SampleSceneDepth(ScreenUV), _ZBufferParams);
    float distanceFade = 1.0 - smoothstep(fadeStart, fadeEnd, eyeDepth);

    outlines = step(thresh, g) * distanceFade;
#endif
}