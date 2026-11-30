using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.VehicleEngine;
using Models.Models.VehicleEngineRules;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "engine", "engineRules", "engineTickData", "isPartialPrediction" })]
	public class VehicleEngineSystem : System<ValueTuple<VehicleEngineModel, VehicleEngineRulesModel, VehicleEngineTickDataModel, bool>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public VehicleEngineSystem()
			: base(0)
		{
		}
	}
}
