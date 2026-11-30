using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings
{
	public class SettingsQualityDescription : EnumItem
	{
		private static readonly Enum<SettingsQualityDescription> _enum;

		[CompilerGenerated]
		private static readonly SettingsQualityDescription _003CMinimum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SettingsQualityDescription _003CLow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SettingsQualityDescription _003CMiddle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SettingsQualityDescription _003CHigh_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SettingsQualityDescription _003CUltra_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SettingsQualityDescription _003CCustom_003Ek__BackingField;

		public static ReadOnlyEnum<SettingsQualityDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static SettingsQualityDescription Minimum
		{
			[CompilerGenerated]
			get
			{
				return _003CMinimum_003Ek__BackingField;
			}
		}

		public static SettingsQualityDescription Low
		{
			[CompilerGenerated]
			get
			{
				return _003CLow_003Ek__BackingField;
			}
		}

		public static SettingsQualityDescription Middle
		{
			[CompilerGenerated]
			get
			{
				return _003CMiddle_003Ek__BackingField;
			}
		}

		public static SettingsQualityDescription High
		{
			[CompilerGenerated]
			get
			{
				return _003CHigh_003Ek__BackingField;
			}
		}

		public static SettingsQualityDescription Ultra
		{
			[CompilerGenerated]
			get
			{
				return _003CUltra_003Ek__BackingField;
			}
		}

		public static SettingsQualityDescription Custom
		{
			[CompilerGenerated]
			get
			{
				return _003CCustom_003Ek__BackingField;
			}
		}

		private SettingsQualityDescription(string id)
			: base(null, 0)
		{
		}
	}
}
