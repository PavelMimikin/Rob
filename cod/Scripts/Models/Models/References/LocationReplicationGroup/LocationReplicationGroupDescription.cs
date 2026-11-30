using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;

namespace Models.References.LocationReplicationGroup
{
	public class LocationReplicationGroupDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int[] _003CLootNodeEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int[] _003CStaticLootObjectEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int[] _003CRandomLootObjectEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int[] _003CPointOfInterestEntityIds_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public int[] LootNodeEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodeEntityIds_003Ek__BackingField;
			}
		}

		public int[] StaticLootObjectEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticLootObjectEntityIds_003Ek__BackingField;
			}
		}

		public int[] RandomLootObjectEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomLootObjectEntityIds_003Ek__BackingField;
			}
		}

		public int[] PointOfInterestEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CPointOfInterestEntityIds_003Ek__BackingField;
			}
		}

		public LocationReplicationGroupDescription(int index, int entityId, Vector3 position, int[] lootNodeEntityIds, int[] staticLootObjectEntityIds, int[] randomLootObjectEntityIds, int[] pointOfInterestEntityIds)
			: base(null, 0)
		{
		}
	}
}
