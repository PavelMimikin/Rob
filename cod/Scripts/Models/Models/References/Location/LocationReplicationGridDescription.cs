using System.Runtime.CompilerServices;
using Models.References.Replication;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Location
{
	[BinarySerializable]
	public class LocationReplicationGridDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly ReplicationGridLayerDescription _003CMidRangeDynamic_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReplicationGridLayerDescription _003CLongRangeDynamic_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReplicationGridLayerDescription _003CShortRangeStatic_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReplicationGridLayerDescription _003CLongRangeStatic_003Ek__BackingField;

		public ReplicationGridLayerDescription MidRangeDynamic
		{
			[CompilerGenerated]
			get
			{
				return _003CMidRangeDynamic_003Ek__BackingField;
			}
		}

		public ReplicationGridLayerDescription LongRangeDynamic
		{
			[CompilerGenerated]
			get
			{
				return _003CLongRangeDynamic_003Ek__BackingField;
			}
		}

		public ReplicationGridLayerDescription ShortRangeStatic
		{
			[CompilerGenerated]
			get
			{
				return _003CShortRangeStatic_003Ek__BackingField;
			}
		}

		public ReplicationGridLayerDescription LongRangeStatic
		{
			[CompilerGenerated]
			get
			{
				return _003CLongRangeStatic_003Ek__BackingField;
			}
		}

		public ReplicationGridLayerDescription this[ReplicationGridLayer layer]
		{
			get
			{
				return null;
			}
		}

		public LocationReplicationGridDescription(string id, int index, ReplicationGridLayerDescription midRangeDynamic, ReplicationGridLayerDescription longRangeDynamic, ReplicationGridLayerDescription shortRangeStatic, ReplicationGridLayerDescription longRangeStatic)
			: base(null, 0)
		{
		}
	}
}
