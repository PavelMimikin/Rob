using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal;

internal struct BuddyAllocation(int level, int index)
{
	public int level = 0;

	public int index = 0;

	public uint2 index2D => default;
}
