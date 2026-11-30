using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.TimeEffect;

namespace Models.Data.TimeEffect
{
	public class TimeEffects : ReferenceMapData<TimeEffectTypeDescription, TimeEffectData>
	{
		public TimeEffects()
			: base((IEnum<TimeEffectTypeDescription>)null, (Func<TimeEffectTypeDescription, TimeEffectData>)null)
		{
		}
	}
}
