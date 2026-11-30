using Models.Models.VehicleSeats;

namespace Models.Models.VehicleEngineRules
{
	public class CarEngineRulesModel : VehicleEngineRulesModel
	{
		public CarEngineRulesModel(VehicleSeatsModel seats)
			: base(null)
		{
		}

		protected override bool IsEngineShouldBeActiveBySpecialRules()
		{
			return false;
		}
	}
}
