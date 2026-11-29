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

namespace Models.Systems;

public class StartBattleStanceSystem : System<(BattleStanceModel battleStanceModel, IEventModel shotEvent, FireModel fireModel, AimingModel aimingModel, AimStateModel aimStateModel, MeleeAttackModel meleeAttackModel, BreakColliderModel breakColliderModel, ItemActionProcessModel itemActionProcess, IWeaponModel weapon, CharacterValidationModel validation)>
{
	protected override void Tick(ITick tick)
	{
	}

	public StartBattleStanceSystem()
		: base(0)
	{
	}
}
