using System;

namespace Utils.InstancedRendering.Data;

[Serializable]
public struct InstanceDrawData(uint visibleInstanceId, float lodFade, float smoothAppearFactor)
{
	public uint VisibleInstanceId = 0u;

	public float LODFade = 0f;

	public float SmoothAppearFactor = 0f;

	public static int Size()
	{
		return 0;
	}
}
