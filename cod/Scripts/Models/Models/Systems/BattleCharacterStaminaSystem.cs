using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStamina;
using Models.Models.BattleCharacterStaminaDamage;
using Models.Models.BattleCharacterStateModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "entityId", "stamina", "staminaDamage", "state" })]
	public abstract class BattleCharacterStaminaSystem : System<ValueTuple<int, BattleCharacterStaminaModel, BattleCharacterStaminaDamageModel, IBattleCharacterStateModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		protected abstract void HandleDamage(int entityId, int damage, long now);

		protected BattleCharacterStaminaSystem()
			: base(0)
		{
		}
	}
}
