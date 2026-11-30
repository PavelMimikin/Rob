using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterCarInput;
using Models.Models.BattleCharacterHelicopterInput;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "carInput", "helicopterInput" })]
	public class ClearBattleCharacterVehiclesInputSystem : System<ValueTuple<BattleCharacterCarInputModel, BattleCharacterHelicopterInputModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public ClearBattleCharacterVehiclesInputSystem()
			: base(0)
		{
		}
	}
}
