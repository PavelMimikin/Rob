using Models.Models.Armor;
using Models.Models.ArrestTarget;
using Models.Models.Health;
using Models.Models.Knockout;
using Models.Models.PrimitiveModel;
using Models.Models.RestoreHealth;
using Models.References.Battle;
using Models.References.Character;

namespace Models.Models.DealDamageRules
{
	public static class DealDamageRules
	{
		public static void WeaponDamage(long now, int damage, ArmorModel armorModel, HealthModel healthModel, KnockoutModel knockoutModel, RestoreHealthModel restoreHealthModel, PlayerRoleDescription roleDescription, ArrestTargetModel arrestTargetModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, out int armorDamage, out int healthDamage)
		{
			armorDamage = default(int);
			healthDamage = default(int);
		}

		public static void NonLethalDamage(long now, int damage, HealthModel healthModel, RestoreHealthModel restoreHealthModel, PlayerRoleDescription roleDescription, out int healthDamage)
		{
			healthDamage = default(int);
		}

		public static void PureDamage(long now, int damage, HealthModel healthModel, KnockoutModel knockoutModel, RestoreHealthModel restoreHealthModel, PlayerRoleDescription roleDescription, ArrestTargetModel arrestTargetModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, out int healthDamage)
		{
			healthDamage = default(int);
		}
	}
}
