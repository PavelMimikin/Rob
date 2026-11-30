using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.PrimitiveModel;
using Models.Models.Request;
using Models.Models.WeaponModel;
using Models.References;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "aimModeRequest", "stateModel", "weaponModel", "aimModeModel" })]
	public class AimModeSystem : System<ValueTuple<RequestModel<AimModeDescription>, IBattleCharacterStateModel, IWeaponModel, IPrimitiveModel<AimModeDescription>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public AimModeSystem()
			: base(0)
		{
		}
	}
}
