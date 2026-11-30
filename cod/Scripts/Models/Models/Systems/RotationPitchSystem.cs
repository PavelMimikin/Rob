using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterReplicatedTransform;
using Models.Models.Knockdown;
using Models.Models.LookDirection;
using Models.Models.TransformModel;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "lookDirectionModel", "battleCharacterSkeletonDeformationDescription", "transformModel", "replicatedTransformModel", "stateModel", "knockdownModel" })]
	public class RotationPitchSystem : System<ValueTuple<LookDirectionModel, BattleCharacterSkeletonDeformationConfig, ITransformModel, CharacterReplicatedTransformModel, IBattleCharacterStateModel, KnockdownModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public RotationPitchSystem()
			: base(0)
		{
		}
	}
}
