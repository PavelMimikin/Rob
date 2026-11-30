using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Grenade.BlindedEffect
{
	public class BlindedEffectDescription : EnumItem
	{
		private static readonly Enum<BlindedEffectDescription> _enum;

		[CompilerGenerated]
		private readonly float _003CRadius_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BlindedEffectDescription _003CBlind0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BlindedEffectDescription _003CBlind1_003Ek__BackingField;

		public static ReadOnlyEnum<BlindedEffectDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public float Radius
		{
			[CompilerGenerated]
			get
			{
				return _003CRadius_003Ek__BackingField;
			}
		}

		public static BlindedEffectDescription Blind0
		{
			[CompilerGenerated]
			get
			{
				return _003CBlind0_003Ek__BackingField;
			}
		}

		public static BlindedEffectDescription Blind1
		{
			[CompilerGenerated]
			get
			{
				return _003CBlind1_003Ek__BackingField;
			}
		}

		public static BlindedEffectDescription GetBlindedEffect(float radius)
		{
			return null;
		}

		private BlindedEffectDescription(string id, float radius)
			: base(null, 0)
		{
		}
	}
}
