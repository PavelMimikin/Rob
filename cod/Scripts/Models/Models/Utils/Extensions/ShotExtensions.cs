using Models.Models.BecomeRobber;
using Models.Models.BreakeColliderModel;
using Models.Models.CharacterCargo;
using Models.Models.CharacterValidation;
using Models.Models.Fire;
using Models.Models.ItemActionProcess;
using Models.Models.Knockout;
using Models.Models.MeleeAttack;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.ShotArgs;
using Models.Models.Sprint;
using Models.References.Weapon;

namespace Models.Utils.Extensions
{
	public static class ShotExtensions
	{
		public static bool ValidateShotInputTimeOffset(long now, long tickPeriod, bool isFirstShotInQueue, long shotPlayerTimeOffset, long shotEndTs)
		{
			return false;
		}

		public static bool ValidateCharacterState(SprintModel sprintModel, QuickSlotSelectProgressModel quickSlotSelectProgressModel, CharacterCargoModel cargoModel, BreakColliderModel breakColliderModel, MeleeAttackModel meleeAttackModel, BecomeRobberModel becomeRobberModel, ItemActionProcessModel itemActionProcessModel, CharacterValidationModel characterValidationModel, KnockoutModel knockoutModel, bool isWeaponBroken)
		{
			return false;
		}

		public static long GetShotStartTs(long shotEndTs, WeaponDescription weapon)
		{
			return 0L;
		}

		public static long GetShotStartTs(FireModel fireModel, ShotArgsModel shotArgsModel)
		{
			return 0L;
		}
	}
}
