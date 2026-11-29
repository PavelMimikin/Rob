using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.VehicleEngine;
using Models.Models.VehicleEngineRules;

namespace Models.Systems;

public class VehicleEngineSystem : System<(VehicleEngineModel engine, VehicleEngineRulesModel engineRules, VehicleEngineTickDataModel engineTickData, bool isPartialPrediction)>
{
	protected override void Tick(ITick tick)
	{
	}

	public VehicleEngineSystem()
		: base(0)
	{
	}
}
