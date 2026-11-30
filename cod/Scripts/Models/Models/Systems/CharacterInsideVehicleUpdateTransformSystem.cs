using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterReplicatedTransform;
using Models.Models.InVehicle;
using Models.Models.TransformModel;
using Models.Models.WorldModel.VehiclesWorld;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "transform", "replicatedTransformModel", "inVehicleModel", "stateModel" })]
	public class CharacterInsideVehicleUpdateTransformSystem : System<ValueTuple<int, ITransformModel, CharacterReplicatedTransformModel, InVehicleModel, IBattleCharacterStateModel>>
	{
		private const float _eps = 1E-05f;

		private readonly VehiclesWorldModel _vehicles;

		private readonly WorldTickData _worldTickData;

		public CharacterInsideVehicleUpdateTransformSystem(VehiclesWorldModel vehicles, WorldTickData worldTickData)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
