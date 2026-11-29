using Framework.Replication.Enum;
using Models.References.Location;
using Models.References.Replication;

namespace Models.ReferencesProject.Descriptions.Location;

public static class LocationReplicationGridDescriptions
{
	private static readonly Enum<LocationReplicationGridDescription> _enum;

	public static ReadOnlyEnum<LocationReplicationGridDescription> Enum => null;

	public static LocationReplicationGridDescription Default { get; }

	public static LocationReplicationGridDescription City { get; }

	private static LocationReplicationGridDescription New(string id, ReplicationGridLayerDescription midRangeDynamic, ReplicationGridLayerDescription longRangeDynamic, ReplicationGridLayerDescription shortRangeStatic, ReplicationGridLayerDescription longRangeStatic)
	{
		return null;
	}
}
