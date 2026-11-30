using Core.Updater;
using Framework.Core.Now;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class LeaveVehicleInputUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InputModel _leaveVehicleInputModel;

		private readonly INow _now;

		private const long _blockTimeAfterInVehicle = 300L;

		private long _endTs;

		private bool _canTrigger;

		public LeaveVehicleInputUpdater(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InputModel leaveVehicleInputModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
