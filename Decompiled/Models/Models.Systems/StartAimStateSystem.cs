using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.BreakeColliderModel;
using Models.Models.CharacterController;
using Models.Models.CharacterValidation;
using Models.Models.Intention;
using Models.Models.MeleeAttack;
using Models.Models.PrimitiveModel;
using Models.Models.Sprint;
using Models.Models.WeaponModel;
using Models.Models.WeaponReload;
using Models.References.Weapon;

namespace Models.Systems;

public class StartAimStateSystem : System<(IPrimitiveModel<bool> targetAiming, AimingModel aiming, AimStateModel aimState, SprintModel sprint, IntentionModel reloadIntention, WeaponReloadModel reload, IWeaponModel weapon, CharacterValidationModel validationModel, CharacterControllerModel characterControllerModel, MeleeAttackModel meleeAttackModel, BreakColliderModel breakCollider)>
{
	protected override void Tick(ITick tick)
	{
	}

	private void StopAiming(AimingModel aiming, AimStateModel aimState, WeaponDescription weapon, long now)
	{
	}

	public StartAimStateSystem()
		: base(0)
	{
	}
}
