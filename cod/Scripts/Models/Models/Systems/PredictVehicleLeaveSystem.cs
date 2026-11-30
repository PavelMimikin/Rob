using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PredictionExtraTime;
using Models.Models.VehicleLeave;

namespace Models.Systems
{
	public class PredictVehicleLeaveSystem : System<VehicleLeaveModel>
	{
		private readonly PredictionExtraTimeModel _predictionExtraTimeModel;

		public PredictVehicleLeaveSystem(PredictionExtraTimeModel predictionExtraTimeModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
