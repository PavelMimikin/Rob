using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Location
{
	[BinarySerializable]
	public class LocationEntersDescription
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<LocationEnterGroupDescription> _003CCommonEnterGroups_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CRespawnEnters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationEnterPoint> _003CCenterEnters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationEnterPoint> _003CFirstTimeRealmBattleEnters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationEnterGroupDescription> _003CSettlersEnterGroups_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int[]> _003CSpotsClosestBorderEnterGroupsIndexes_003Ek__BackingField;

		public IReadOnlyList<LocationEnterGroupDescription> CommonEnterGroups
		{
			[CompilerGenerated]
			get
			{
				return _003CCommonEnterGroups_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OrientedPoint> RespawnEnters
		{
			[CompilerGenerated]
			get
			{
				return _003CRespawnEnters_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationEnterPoint> CenterEnters
		{
			[CompilerGenerated]
			get
			{
				return _003CCenterEnters_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationEnterPoint> FirstTimeRealmBattleEnters
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstTimeRealmBattleEnters_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationEnterGroupDescription> SettlersEnterGroups
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlersEnterGroups_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int[]> SpotsClosestBorderEnterGroupsIndexes
		{
			[CompilerGenerated]
			get
			{
				return _003CSpotsClosestBorderEnterGroupsIndexes_003Ek__BackingField;
			}
		}

		public LocationEntersDescription(IReadOnlyList<LocationEnterGroupDescription> commonEnterGroups, IReadOnlyList<OrientedPoint> respawnEnters, IReadOnlyList<LocationEnterPoint> centerEnters, IReadOnlyList<LocationEnterPoint> firstTimeRealmBattleEnters, IReadOnlyList<LocationEnterGroupDescription> settlersEnterGroups, IReadOnlyList<int[]> spotsClosestBorderEnterGroupsIndexes)
		{
		}
	}
}
