namespace UnityEngine.Rendering;

internal struct FrameTimeSample
{
	internal float FramesPerSecond = 0f;

	internal float FullFrameTime = 0f;

	internal float MainThreadCPUFrameTime = 0f;

	internal float MainThreadCPUPresentWaitTime = 0f;

	internal float RenderThreadCPUFrameTime = 0f;

	internal float GPUFrameTime = 0f;

	internal FrameTimeSample(float initValue)
	{
	}
}
