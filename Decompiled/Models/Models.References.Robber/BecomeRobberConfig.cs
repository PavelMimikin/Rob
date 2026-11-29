using References.Attributes;

namespace Models.References.Robber;

[BinarySerializable]
public class BecomeRobberConfig
{
	public long PreCastDurationTime { get; }

	public long PostCastDurationTime { get; }

	public long CastDurationTime { get; }

	public long ProcessDurationTime { get; }

	public BecomeRobberConfig(long preCastDurationTime, long postCastDurationTime, long castDurationTime)
	{
	}
}
