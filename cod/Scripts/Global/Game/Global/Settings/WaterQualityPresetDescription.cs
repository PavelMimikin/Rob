using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings
{
	public class WaterQualityPresetDescription : EnumItem
	{
		private static readonly Enum<WaterQualityPresetDescription> _enum;

		[CompilerGenerated]
		private static readonly WaterQualityPresetDescription _003CMinimum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly WaterQualityPresetDescription _003CLow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly WaterQualityPresetDescription _003CMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly WaterQualityPresetDescription _003CHigh_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly WaterQualityPresetDescription _003CMaximum_003Ek__BackingField;

		public static ReadOnlyEnum<WaterQualityPresetDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static WaterQualityPresetDescription Minimum
		{
			[CompilerGenerated]
			get
			{
				return _003CMinimum_003Ek__BackingField;
			}
		}

		public static WaterQualityPresetDescription Low
		{
			[CompilerGenerated]
			get
			{
				return _003CLow_003Ek__BackingField;
			}
		}

		public static WaterQualityPresetDescription Medium
		{
			[CompilerGenerated]
			get
			{
				return _003CMedium_003Ek__BackingField;
			}
		}

		public static WaterQualityPresetDescription High
		{
			[CompilerGenerated]
			get
			{
				return _003CHigh_003Ek__BackingField;
			}
		}

		public static WaterQualityPresetDescription Maximum
		{
			[CompilerGenerated]
			get
			{
				return _003CMaximum_003Ek__BackingField;
			}
		}

		private WaterQualityPresetDescription(string id)
			: base(null, 0)
		{
		}
	}
}
