using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStamina;
using Models.Models.BattleCharacterStaminaDamage;
using Models.Models.BattleCharacterStateModel;

namespace Models.Systems;

public abstract class BattleCharacterStaminaSystem : System<(int entityId, BattleCharacterStaminaModel stamina, BattleCharacterStaminaDamageModel staminaDamage, IBattleCharacterStateModel state)>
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
