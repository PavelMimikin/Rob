using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.LookDirection;
using Models.Models.LookDirectionInput;
using Models.Models.ReplicatedLookDirection;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "lookDirectionInput", "lookDirection", "replicatedLookDirectionModel", "physicsCharacterDescription" })]
	public class LookDirectionSystem : System<ValueTuple<LookDirectionInputModel, LookDirectionModel, ReplicatedLookDirectionModel, PhysicsCharacterConfig>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public LookDirectionSystem()
			: base(0)
		{
		}
	}
}
