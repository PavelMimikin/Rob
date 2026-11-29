namespace UnityEngine.Rendering.RenderGraphModule;

public struct BufferDesc
{
	public int count = 0;

	public int stride = 0;

	public string name = null;

	public Target target = (Target)0;

	public UsageFlags usageFlags = (UsageFlags)0;

	public BufferDesc(int count, int stride)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
	}

	public BufferDesc(int count, int stride, Target target)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
