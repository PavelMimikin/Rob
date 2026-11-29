using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterValidation;
using Models.Models.ReloadParams;
using Models.Models.WeaponReload;
using Models.References.Weapon;

namespace Models.Systems;

public class FinishReloadSystem : System<(WeaponReloadModel reload, IBattleCharacterStateModel stateModel, ReloadParamsModel reloadParamsModel, CharacterValidationModel validationModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	private void Cast(ReloadParamsModel reloadParamsModel, WeaponReloadModel reload, WeaponDescription weapon)
	{
	}

	private void StopReload(WeaponReloadModel weaponReloadModel, ReloadParamsModel reloadParamsModel)
	{
	}

	public FinishReloadSystem()
		: base(0)
	{
	}
}
