using System.Runtime.CompilerServices;

namespace Utils.InstancedRendering.Data
{
	[IsReadOnly]
	public struct LodSpan
	{
		public readonly int StartInstanceIndex;

		public readonly int Count;

		public LodSpan(int startInstanceIndex, int count)
		{
			StartInstanceIndex = 0;
			Count = 0;
		}
	}
}
