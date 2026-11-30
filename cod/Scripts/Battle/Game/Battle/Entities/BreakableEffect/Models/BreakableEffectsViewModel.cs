using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Battle.Entities.BreakableEffect.Models
{
	public class BreakableEffectsViewModel
	{
		[CompilerGenerated]
		private readonly HashSet<BreakableEffectData> _003CChangedEffectDatas_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<BreakableEffectZoneData> _003CZoneDatas_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<int, BreakableEffectData> _003CSpatialStructIdToData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<BreakableEffectData, BreakableEffectZoneData> _003CEffectDataToZone_003Ek__BackingField;

		public long ClosestZoneResetTs { get; set; }

		public HashSet<BreakableEffectData> ChangedEffectDatas
		{
			[CompilerGenerated]
			get
			{
				return _003CChangedEffectDatas_003Ek__BackingField;
			}
		}

		public List<BreakableEffectZoneData> ZoneDatas
		{
			[CompilerGenerated]
			get
			{
				return _003CZoneDatas_003Ek__BackingField;
			}
		}

		public Dictionary<int, BreakableEffectData> SpatialStructIdToData
		{
			[CompilerGenerated]
			get
			{
				return _003CSpatialStructIdToData_003Ek__BackingField;
			}
		}

		public Dictionary<BreakableEffectData, BreakableEffectZoneData> EffectDataToZone
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectDataToZone_003Ek__BackingField;
			}
		}
	}
}
