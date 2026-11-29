using References.Attributes;

namespace Models.References.Replication;

[BinarySerializable]
public enum ReplicationGridLayer : byte
{
	MidRangeDynamic,
	LongRangeDynamic,
	ShortRangeStatic,
	LongRangeStatic
}
