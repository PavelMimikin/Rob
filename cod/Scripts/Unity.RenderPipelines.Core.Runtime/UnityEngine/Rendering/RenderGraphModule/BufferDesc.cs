namespace UnityEngine.Rendering.RenderGraphModule
{
	public struct BufferDesc
	{
		public int count;

		public int stride;

		public string name;

		public Target target;

		public UsageFlags usageFlags;

		public BufferDesc(int count, int stride)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			this.count = 0;
			this.stride = 0;
			name = null;
			target = (Target)0;
			usageFlags = (UsageFlags)0;
		}

		public BufferDesc(int count, int stride, Target target)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			this.count = 0;
			this.stride = 0;
			name = null;
			this.target = (Target)0;
			usageFlags = (UsageFlags)0;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
