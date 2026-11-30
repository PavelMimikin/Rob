using System;
using System.Runtime.CompilerServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"targetAiming", "aiming", "aimState", "sprint", "reloadIntention", "reload", "weapon", "validationModel", "characterControllerModel", "meleeAttackModel",
		"breakCollider", null, null, null, null
	})]
	public class StartAimStateSystem : System<ValueTuple<IPrimitiveModel<bool>, AimingModel, AimStateModel, SprintModel, IntentionModel, WeaponReloadModel, IWeaponModel, ValueTuple<CharacterValidationModel, CharacterControllerModel, MeleeAttackModel, BreakColliderModel>>>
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
}
