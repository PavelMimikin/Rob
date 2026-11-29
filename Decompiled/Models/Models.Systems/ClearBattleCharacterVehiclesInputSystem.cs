using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterCarInput;
using Models.Models.BattleCharacterHelicopterInput;

namespace Models.Systems;

public class ClearBattleCharacterVehiclesInputSystem : System<(BattleCharacterCarInputModel carInput, BattleCharacterHelicopterInputModel helicopterInput)>
{
	protected override void Tick(ITick tick)
	{
	}

	public ClearBattleCharacterVehiclesInputSystem()
		: base(0)
	{
	}
}
