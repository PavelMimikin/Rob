namespace IK
{
	public interface IBlendingPose
	{
		bool RecalculateData(BlendArgs blendArgs);
	}
	public interface IBlendingPose<out T> : IBlendingPose
	{
		T GetData(BlendArgs blendArgs);
	}
}
