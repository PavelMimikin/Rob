using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;

namespace Game.Battle.Entities.BreakableEffect.Models
{
	public class BreakableEffectZoneData
	{
		[CompilerGenerated]
		private readonly List<BreakableEffectData> _003CEffectDatas_003Ek__BackingField;

		public Vector3 Center { get; set; }

		public AABB Aabb { get; set; }

		public bool IsMarkedForReset { get; set; }

		public long ResetTs { get; set; }

		public List<BreakableEffectData> EffectDatas
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectDatas_003Ek__BackingField;
			}
		}
	}
}
