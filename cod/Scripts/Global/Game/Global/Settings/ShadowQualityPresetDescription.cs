using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings
{
	public class ShadowQualityPresetDescription : EnumItem
	{
		private static readonly Enum<ShadowQualityPresetDescription> _enum;

		[CompilerGenerated]
		private static readonly ShadowQualityPresetDescription _003CDisabled_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShadowQualityPresetDescription _003CLow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShadowQualityPresetDescription _003CMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShadowQualityPresetDescription _003CHigh_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShadowQualityPresetDescription _003CMaximum_003Ek__BackingField;

		public static ReadOnlyEnum<ShadowQualityPresetDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ShadowQualityPresetDescription Disabled
		{
			[CompilerGenerated]
			get
			{
				return _003CDisabled_003Ek__BackingField;
			}
		}

		public static ShadowQualityPresetDescription Low
		{
			[CompilerGenerated]
			get
			{
				return _003CLow_003Ek__BackingField;
			}
		}

		public static ShadowQualityPresetDescription Medium
		{
			[CompilerGenerated]
			get
			{
				return _003CMedium_003Ek__BackingField;
			}
		}

		public static ShadowQualityPresetDescription High
		{
			[CompilerGenerated]
			get
			{
				return _003CHigh_003Ek__BackingField;
			}
		}

		public static ShadowQualityPresetDescription Maximum
		{
			[CompilerGenerated]
			get
			{
				return _003CMaximum_003Ek__BackingField;
			}
		}

		private ShadowQualityPresetDescription(string id)
			: base(null, 0)
		{
		}
	}
}
