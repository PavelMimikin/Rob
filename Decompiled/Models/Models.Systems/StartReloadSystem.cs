using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterInterrupt;
using Models.Models.CharacterValidation;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.Intention;
using Models.Models.MeleeAttack;
using Models.Models.ReloadParams;
using Models.Models.Sprint;
using Models.Models.WeaponReload;
using Models.Models.WorldInterruptModel;

namespace Models.Systems;

public class StartReloadSystem : System<(IEventModel startReloadEvent, WeaponReloadModel weaponReload, IntentionModel reloadIntention, AimingModel aiming, AimStateModel aimStateModel, SprintModel sprintModel, FireModel fireModel, IBattleCharacterStateModel stateModel, ReloadParamsModel reloadParamsModel, CharacterInterruptModel interruptModel, MeleeAttackModel meleeAttackModel, CharacterValidationModel validationModel)>
{
	private readonly IWorldInterruptModel _worldInterruptModel;

	public StartReloadSystem(IWorldInterruptModel worldInterruptModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
