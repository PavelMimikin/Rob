using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterVelocity;
using Models.Models.LastPosition;
using Models.Models.TransformModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "transformModel", "lastPositionModel", "velocityModel", "stateModel" })]
	public class UpdatePhysicsSceneVelocitySystem : System<ValueTuple<ITransformModel, LastPositionModel, CharacterVelocityModel, IBattleCharacterStateModel>>
	{
		private const float _eps = 1E-05f;

		protected override void Tick(ITick tick)
		{
		}

		public UpdatePhysicsSceneVelocitySystem()
			: base(0)
		{
		}
	}
}
