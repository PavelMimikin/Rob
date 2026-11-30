using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[IsReadOnly]
	internal struct PooledResourceEntry<Type> where Type : class
	{
		public readonly Type resource;

		public readonly int frameIndex;

		public readonly int executionCount;

		public PooledResourceEntry(Type resource, int frameIndex, int executionCount)
		{
			this.resource = null;
			this.frameIndex = 0;
			this.executionCount = 0;
		}
	}
}
