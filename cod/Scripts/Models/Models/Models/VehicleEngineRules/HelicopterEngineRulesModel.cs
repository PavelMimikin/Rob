using Models.Models.TickDataModels.Vehicle;
using Models.Models.VehicleSeats;

namespace Models.Models.VehicleEngineRules
{
	public class HelicopterEngineRulesModel : VehicleEngineRulesModel
	{
		private readonly VehicleTransformTickDataModel _transformTickData;

		public HelicopterEngineRulesModel(VehicleSeatsModel seats, VehicleTransformTickDataModel transformTickData)
			: base(null)
		{
		}

		protected override bool IsEngineShouldBeActiveBySpecialRules()
		{
			return false;
		}
	}
}
