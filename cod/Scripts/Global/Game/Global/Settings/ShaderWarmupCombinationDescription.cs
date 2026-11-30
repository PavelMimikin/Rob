using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings
{
	public class ShaderWarmupCombinationDescription : EnumItem
	{
		private static readonly Enum<ShaderWarmupCombinationDescription> _enum;

		[CompilerGenerated]
		private readonly bool _003CShadows_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CAdditionalShadows_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHBAO_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShaderWarmupCombinationDescription _003CShadowsAdditionalShadowsHBAO_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShaderWarmupCombinationDescription _003CShadowsAdditionalShadows_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShaderWarmupCombinationDescription _003CShadowsOnly_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShaderWarmupCombinationDescription _003CNone_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShaderWarmupCombinationDescription _003CHBAOOnly_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShaderWarmupCombinationDescription _003CShadowsHBAO_003Ek__BackingField;

		public static ReadOnlyEnum<ShaderWarmupCombinationDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public bool Shadows
		{
			[CompilerGenerated]
			get
			{
				return _003CShadows_003Ek__BackingField;
			}
		}

		public bool AdditionalShadows
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalShadows_003Ek__BackingField;
			}
		}

		public bool HBAO
		{
			[CompilerGenerated]
			get
			{
				return _003CHBAO_003Ek__BackingField;
			}
		}

		public static ShaderWarmupCombinationDescription ShadowsAdditionalShadowsHBAO
		{
			[CompilerGenerated]
			get
			{
				return _003CShadowsAdditionalShadowsHBAO_003Ek__BackingField;
			}
		}

		public static ShaderWarmupCombinationDescription ShadowsAdditionalShadows
		{
			[CompilerGenerated]
			get
			{
				return _003CShadowsAdditionalShadows_003Ek__BackingField;
			}
		}

		public static ShaderWarmupCombinationDescription ShadowsOnly
		{
			[CompilerGenerated]
			get
			{
				return _003CShadowsOnly_003Ek__BackingField;
			}
		}

		public static ShaderWarmupCombinationDescription None
		{
			[CompilerGenerated]
			get
			{
				return _003CNone_003Ek__BackingField;
			}
		}

		public static ShaderWarmupCombinationDescription HBAOOnly
		{
			[CompilerGenerated]
			get
			{
				return _003CHBAOOnly_003Ek__BackingField;
			}
		}

		public static ShaderWarmupCombinationDescription ShadowsHBAO
		{
			[CompilerGenerated]
			get
			{
				return _003CShadowsHBAO_003Ek__BackingField;
			}
		}

		private ShaderWarmupCombinationDescription(string id, bool shadows, bool additionalShadows, bool hbao)
			: base(null, 0)
		{
		}

		public static ShaderWarmupCombinationDescription From(bool shadows, bool additionalShadows, bool hbao)
		{
			return null;
		}

		public static ShaderWarmupCombinationDescription From(GameSettingsModel settings, AdvancedGameSettings advancedGameSettings)
		{
			return null;
		}

		public bool Includes(ShaderWarmupCombinationDescription combination)
		{
			return false;
		}
	}
}
