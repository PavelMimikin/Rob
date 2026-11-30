using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings
{
	public class GrassQualityPresetDescription : EnumItem
	{
		private static readonly Enum<GrassQualityPresetDescription> _enum;

		private static readonly Enum<GrassQualityPresetDescription> _enumWithoutDisabled;

		[CompilerGenerated]
		private static readonly GrassQualityPresetDescription _003CLow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrassQualityPresetDescription _003CMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrassQualityPresetDescription _003CHigh_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrassQualityPresetDescription _003CMaximum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrassQualityPresetDescription _003CDisabled_003Ek__BackingField;

		public static ReadOnlyEnum<GrassQualityPresetDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ReadOnlyEnum<GrassQualityPresetDescription> EnumWithoutDisabled
		{
			get
			{
				return null;
			}
		}

		public static GrassQualityPresetDescription Low
		{
			[CompilerGenerated]
			get
			{
				return _003CLow_003Ek__BackingField;
			}
		}

		public static GrassQualityPresetDescription Medium
		{
			[CompilerGenerated]
			get
			{
				return _003CMedium_003Ek__BackingField;
			}
		}

		public static GrassQualityPresetDescription High
		{
			[CompilerGenerated]
			get
			{
				return _003CHigh_003Ek__BackingField;
			}
		}

		public static GrassQualityPresetDescription Maximum
		{
			[CompilerGenerated]
			get
			{
				return _003CMaximum_003Ek__BackingField;
			}
		}

		public static GrassQualityPresetDescription Disabled
		{
			[CompilerGenerated]
			get
			{
				return _003CDisabled_003Ek__BackingField;
			}
		}

		private GrassQualityPresetDescription(string id)
			: base(null, 0)
		{
		}
	}
}
