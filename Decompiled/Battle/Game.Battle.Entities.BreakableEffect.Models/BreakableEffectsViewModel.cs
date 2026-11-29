using System.Collections.Generic;

namespace Game.Battle.Entities.BreakableEffect.Models;

public class BreakableEffectsViewModel
{
	public long ClosestZoneResetTs { get; set; }

	public HashSet<BreakableEffectData> ChangedEffectDatas { get; }

	public List<BreakableEffectZoneData> ZoneDatas { get; }

	public Dictionary<int, BreakableEffectData> SpatialStructIdToData { get; }

	public Dictionary<BreakableEffectData, BreakableEffectZoneData> EffectDataToZone { get; }
}
