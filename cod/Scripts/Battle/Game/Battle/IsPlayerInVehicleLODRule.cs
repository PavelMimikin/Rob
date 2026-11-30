using Game.Battle.EntityModel.Car;

namespace Game.Battle
{
	public class IsPlayerInVehicleLODRule : LODRule
	{
		private readonly CarClientModel _carModel;

		private readonly bool _isInVehicle;

		private readonly DistanceLODRule _distanceLODRule;

		public IsPlayerInVehicleLODRule(CarClientModel carModel, bool isInVehicle, DistanceLODRule distanceLODRule)
		{
		}

		public override bool CanUpdate()
		{
			return false;
		}
	}
}
