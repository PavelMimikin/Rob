using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterVelocity;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "velocityModel", "stateModel" })]
	public class CharacterInsideVehicleUpdateVelocitySystem : System<ValueTuple<CharacterVelocityModel, IBattleCharacterStateModel>>
	{
		private const float _eps = 1E-05f;

		protected override void Tick(ITick tick)
		{
		}

		public CharacterInsideVehicleUpdateVelocitySystem()
			: base(0)
		{
		}
	}
}
