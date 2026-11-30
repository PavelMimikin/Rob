using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.TimeEffect;

namespace Models.ReferencesProject.Descriptions.TimeEffect
{
	public static class TimeEffectTypeDescriptions
	{
		private static readonly Enum<TimeEffectTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly TimeEffectTypeDescription _003CHeal_003Ek__BackingField;

		public static ReadOnlyEnum<TimeEffectTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static TimeEffectTypeDescription Heal
		{
			[CompilerGenerated]
			get
			{
				return _003CHeal_003Ek__BackingField;
			}
		}

		private static TimeEffectTypeDescription New(string id)
		{
			return null;
		}
	}
}
