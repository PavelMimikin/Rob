using References.Attributes;

namespace Models.References.Replication
{
	[BinarySerializable]
	public enum ReplicationGridLayer : byte
	{
		MidRangeDynamic = 0,
		LongRangeDynamic = 1,
		ShortRangeStatic = 2,
		LongRangeStatic = 3
	}
}
