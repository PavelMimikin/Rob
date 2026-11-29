using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;

namespace Game.Battle.Entities.BreakableEffect.Models;

public class BreakableEffectZoneData
{
	public Vector3 Center { get; set; }

	public AABB Aabb { get; set; }

	public bool IsMarkedForReset { get; set; }

	public long ResetTs { get; set; }

	public List<BreakableEffectData> EffectDatas { get; }
}
