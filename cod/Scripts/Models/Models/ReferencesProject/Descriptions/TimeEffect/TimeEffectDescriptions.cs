using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.TimeEffect;

namespace Models.ReferencesProject.Descriptions.TimeEffect
{
	public static class TimeEffectDescriptions
	{
		private static readonly Enum<TimeEffectDescription> _enum;

		[CompilerGenerated]
		private static readonly TimeEffectDescription _003CHeal0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TimeEffectDescription _003CHeal1_003Ek__BackingField;

		public static ReadOnlyEnum<TimeEffectDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static TimeEffectDescription Heal0
		{
			[CompilerGenerated]
			get
			{
				return _003CHeal0_003Ek__BackingField;
			}
		}

		public static TimeEffectDescription Heal1
		{
			[CompilerGenerated]
			get
			{
				return _003CHeal1_003Ek__BackingField;
			}
		}

		private static TimeEffectDescription New(string id, TimeEffectTypeDescription type, long period, int ticksCount, int health)
		{
			return null;
		}
	}
}
