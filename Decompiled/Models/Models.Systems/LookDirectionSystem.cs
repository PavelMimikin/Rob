using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.LookDirection;
using Models.Models.LookDirectionInput;
using Models.Models.ReplicatedLookDirection;
using Models.References.Character;

namespace Models.Systems;

public class LookDirectionSystem : System<(LookDirectionInputModel lookDirectionInput, LookDirectionModel lookDirection, ReplicatedLookDirectionModel replicatedLookDirectionModel, PhysicsCharacterConfig physicsCharacterDescription)>
{
	protected override void Tick(ITick tick)
	{
	}

	public LookDirectionSystem()
		: base(0)
	{
	}
}
