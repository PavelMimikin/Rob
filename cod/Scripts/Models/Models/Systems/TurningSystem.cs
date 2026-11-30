using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BattleStance;
using Models.Models.CharacterVelocity;
using Models.Models.Knockdown;
using Models.Models.LookDirection;
using Models.Models.TransformModel;
using Models.Models.Turning;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "turningModel", "velocityModel", "transformModel", "lookDirectionModel", "battleCharacterSkeletonDeformationDescription", "battleStanceModel", "stateModel", "knockdownModel", null })]
	public class TurningSystem : System<ValueTuple<TurningModel, CharacterVelocityModel, ITransformModel, LookDirectionModel, BattleCharacterSkeletonDeformationConfig, BattleStanceModel, IBattleCharacterStateModel, ValueTuple<KnockdownModel>>>
	{
		private const float _eps = 1E-05f;

		protected override void Tick(ITick tick)
		{
		}

		public TurningSystem()
			: base(0)
		{
		}
	}
}
