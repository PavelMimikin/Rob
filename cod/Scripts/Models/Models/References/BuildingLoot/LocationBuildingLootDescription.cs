using System.Numerics;
using System.Runtime.CompilerServices;

namespace Models.References.BuildingLoot
{
	public class LocationBuildingLootDescription
	{
		[CompilerGenerated]
		private readonly BuildingLootEntityIds _003CEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		public BuildingLootEntityIds EntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityIds_003Ek__BackingField;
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

		public LocationBuildingLootDescription(BuildingLootEntityIds entityIds, Vector3 position)
		{
		}
	}
}
