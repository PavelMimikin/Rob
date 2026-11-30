namespace UnityEngine.Rendering.RenderGraphModule
{
	internal abstract class IRenderGraphResourcePool
	{
		public bool IntraFrameMemoryAliasing { get; set; }

		public abstract void PurgeUnusedResources(int currentFrameIndex);

		public abstract void Cleanup();

		public abstract void CheckFrameAllocation(bool onException, int frameIndex);

		public abstract void LogResources(RenderGraphLogger logger);
	}
}
