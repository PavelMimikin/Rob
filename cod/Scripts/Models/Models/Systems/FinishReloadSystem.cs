using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterValidation;
using Models.Models.ReloadParams;
using Models.Models.WeaponReload;
using Models.References.Weapon;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "reload", "stateModel", "reloadParamsModel", "validationModel" })]
	public class FinishReloadSystem : System<ValueTuple<WeaponReloadModel, IBattleCharacterStateModel, ReloadParamsModel, CharacterValidationModel>>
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
}
