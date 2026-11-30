using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.BattleStance;
using Models.Models.BreakeColliderModel;
using Models.Models.CharacterValidation;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.ItemActionProcess;
using Models.Models.MeleeAttack;
using Models.Models.WeaponModel;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"battleStanceModel", "shotEvent", "fireModel", "aimingModel", "aimStateModel", "meleeAttackModel", "breakColliderModel", "itemActionProcess", "weapon", "validation",
		null, null, null
	})]
	public class StartBattleStanceSystem : System<ValueTuple<BattleStanceModel, IEventModel, FireModel, AimingModel, AimStateModel, MeleeAttackModel, BreakColliderModel, ValueTuple<ItemActionProcessModel, IWeaponModel, CharacterValidationModel>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public StartBattleStanceSystem()
			: base(0)
		{
		}
	}
}
