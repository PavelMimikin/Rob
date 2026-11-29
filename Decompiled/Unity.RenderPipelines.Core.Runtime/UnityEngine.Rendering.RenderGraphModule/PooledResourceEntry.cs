namespace UnityEngine.Rendering.RenderGraphModule;

internal readonly struct PooledResourceEntry<Type>(Type resource, int frameIndex, int executionCount) where Type : class
{
	public readonly Type resource = null;

	public readonly int frameIndex = 0;

	public readonly int executionCount = 0;
}
