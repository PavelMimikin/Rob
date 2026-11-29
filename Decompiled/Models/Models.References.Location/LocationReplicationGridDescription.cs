using Models.References.Replication;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Location;

[BinarySerializable]
public class LocationReplicationGridDescription : MyEnumItem
{
	public ReplicationGridLayerDescription MidRangeDynamic { get; }

	public ReplicationGridLayerDescription LongRangeDynamic { get; }

	public ReplicationGridLayerDescription ShortRangeStatic { get; }

	public ReplicationGridLayerDescription LongRangeStatic { get; }

	public ReplicationGridLayerDescription this[ReplicationGridLayer layer] => null;

	public LocationReplicationGridDescription(string id, int index, ReplicationGridLayerDescription midRangeDynamic, ReplicationGridLayerDescription longRangeDynamic, ReplicationGridLayerDescription shortRangeStatic, ReplicationGridLayerDescription longRangeStatic)
		: base(null, 0)
	{
	}
}
