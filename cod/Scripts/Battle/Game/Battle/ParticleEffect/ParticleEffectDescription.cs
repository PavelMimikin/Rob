using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Battle.ParticleEffect
{
	public class ParticleEffectDescription : EnumItem
	{
		private static readonly Enum<ParticleEffectDescription> _enum;

		[CompilerGenerated]
		private static readonly ParticleEffectDescription _003CDesertSandSmall_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ParticleEffectDescription _003CDesertSandMiddle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ParticleEffectDescription _003CDesertSandBig_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ParticleEffectDescription _003CDesertSandLedgesBig_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ParticleEffectDescription _003CDesertSandLedgeFallingBig_003Ek__BackingField;

		public static ReadOnlyEnum<ParticleEffectDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ParticleEffectDescription DesertSandSmall
		{
			[CompilerGenerated]
			get
			{
				return _003CDesertSandSmall_003Ek__BackingField;
			}
		}

		public static ParticleEffectDescription DesertSandMiddle
		{
			[CompilerGenerated]
			get
			{
				return _003CDesertSandMiddle_003Ek__BackingField;
			}
		}

		public static ParticleEffectDescription DesertSandBig
		{
			[CompilerGenerated]
			get
			{
				return _003CDesertSandBig_003Ek__BackingField;
			}
		}

		public static ParticleEffectDescription DesertSandLedgesBig
		{
			[CompilerGenerated]
			get
			{
				return _003CDesertSandLedgesBig_003Ek__BackingField;
			}
		}

		public static ParticleEffectDescription DesertSandLedgeFallingBig
		{
			[CompilerGenerated]
			get
			{
				return _003CDesertSandLedgeFallingBig_003Ek__BackingField;
			}
		}

		private ParticleEffectDescription(string id)
			: base(null, 0)
		{
		}
	}
}
