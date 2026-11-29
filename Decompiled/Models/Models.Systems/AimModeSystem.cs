using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.PrimitiveModel;
using Models.Models.Request;
using Models.Models.WeaponModel;
using Models.References;

namespace Models.Systems;

public class AimModeSystem : System<(RequestModel<AimModeDescription> aimModeRequest, IBattleCharacterStateModel stateModel, IWeaponModel weaponModel, IPrimitiveModel<AimModeDescription> aimModeModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public AimModeSystem()
		: base(0)
	{
	}
}
