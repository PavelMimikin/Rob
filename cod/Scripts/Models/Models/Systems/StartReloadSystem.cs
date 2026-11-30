using System;
using System.Runtime.CompilerServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"startReloadEvent", "weaponReload", "reloadIntention", "aiming", "aimStateModel", "sprintModel", "fireModel", "stateModel", "reloadParamsModel", "interruptModel",
		"meleeAttackModel", "validationModel", null, null, null, null, null
	})]
	public class StartReloadSystem : System<ValueTuple<IEventModel, WeaponReloadModel, IntentionModel, AimingModel, AimStateModel, SprintModel, FireModel, ValueTuple<IBattleCharacterStateModel, ReloadParamsModel, CharacterInterruptModel, MeleeAttackModel, CharacterValidationModel>>>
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
}
