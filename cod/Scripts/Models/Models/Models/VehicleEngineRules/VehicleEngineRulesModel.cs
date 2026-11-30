using Models.Models.VehicleSeats;

namespace Models.Models.VehicleEngineRules
{
	public abstract class VehicleEngineRulesModel
	{
		private readonly VehicleSeatsModel _seats;

		protected VehicleEngineRulesModel(VehicleSeatsModel seats)
		{
		}

		public bool IsEngineShouldBeActive()
		{
			return false;
		}

		protected abstract bool IsEngineShouldBeActiveBySpecialRules();
	}
}
