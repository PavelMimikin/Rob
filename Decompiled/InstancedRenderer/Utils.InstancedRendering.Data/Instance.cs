using System;

namespace Utils.InstancedRendering.Data;

[Serializable]
public struct Instance(int id, float distance, float lodFade = 1f, float smoothAppearFactor = 0f) : IComparable<Instance>
{
	public int ID = 0;

	public float Distance = 0f;

	public float LODFade = 0f;

	public float SmoothAppearFactor = 0f;

	public int CompareTo(Instance other)
	{
		return 0;
	}
}
