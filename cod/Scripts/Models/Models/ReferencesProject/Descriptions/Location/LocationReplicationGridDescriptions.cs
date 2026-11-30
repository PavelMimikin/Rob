using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Location;
using Models.References.Replication;

namespace Models.ReferencesProject.Descriptions.Location
{
	public static class LocationReplicationGridDescriptions
	{
		private static readonly Enum<LocationReplicationGridDescription> _enum;

		[CompilerGenerated]
		private static readonly LocationReplicationGridDescription _003CDefault_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationReplicationGridDescription _003CCity_003Ek__BackingField;

		public static ReadOnlyEnum<LocationReplicationGridDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static LocationReplicationGridDescription Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		public static LocationReplicationGridDescription City
		{
			[CompilerGenerated]
			get
			{
				return _003CCity_003Ek__BackingField;
			}
		}

		private static LocationReplicationGridDescription New(string id, ReplicationGridLayerDescription midRangeDynamic, ReplicationGridLayerDescription longRangeDynamic, ReplicationGridLayerDescription shortRangeStatic, ReplicationGridLayerDescription longRangeStatic)
		{
			return null;
		}
	}
}
