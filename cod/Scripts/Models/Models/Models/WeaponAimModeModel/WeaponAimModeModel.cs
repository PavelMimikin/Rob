using Models.Models.Aiming;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Weapon;

namespace Models.Models.WeaponAimModeModel
{
	public static class WeaponAimModeModel
	{
		public static WeaponAimModeDescription GetMode(IPrimitiveModel<AimModeDescription> aimModeModel, WeaponDescription weapon)
		{
			return null;
		}

		public static bool ShouldUseLeftShoulderForCamera(IPrimitiveModel<AimModeDescription> aimModeModel, WeaponDescription weapon, AimingModel aimingModel, IPrimitiveModel<bool> leftShoulderView)
		{
			return false;
		}

		public static AimModeDescription GetAimMode(IPrimitiveModel<AimModeDescription> aimModeModel, WeaponDescription weapon)
		{
			return null;
		}
	}
}
