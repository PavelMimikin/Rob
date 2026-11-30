using Game.Battle.EntityModel.BattleCharacter.Location;
using Game.Battle.Equipment.Weapon;
using Models.Models.Aiming;
using Models.Models.WeaponModel;

namespace Game.Battle.Entities.Player
{
	public static class TargetCharacterRules
	{
		public const float RaycastOffset = 0.001f;

		public static readonly int DefaultMask;

		public static readonly int Mask;

		public static float GetTargetDistance(IsHiddenModel hiddenModel, IWeaponModel weaponModel, WeaponViewDescriptions weaponViewDescriptions)
		{
			return 0f;
		}

		public static float GetOverlayDistance(IsHiddenModel hiddenModel, IWeaponModel weaponModel, AimingModel aimingModel, WeaponViewDescriptions weaponViewDescriptions)
		{
			return 0f;
		}
	}
}
