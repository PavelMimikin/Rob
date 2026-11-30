using Framework.Replication.Data.Primitive;
using Models.References.DamageZone;

namespace Models.Models.BattleCharacterDamageZone
{
	public class BattleCharacterDamageZoneModel
	{
		private readonly IPrimitiveData<DamageZoneEffectDescription> _effect;

		public DamageZoneEffectDescription LastEffect { get; set; }

		public DamageZoneEffectDescription Effect
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long DamageCooldownEndTs { get; set; }

		public BattleCharacterDamageZoneModel(IPrimitiveData<DamageZoneEffectDescription> effect)
		{
		}
	}
}
