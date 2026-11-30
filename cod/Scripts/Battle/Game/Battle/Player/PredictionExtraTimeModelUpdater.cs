using ClientCore.Time;
using Core.Updater;
using Models.Models.PredictionExtraTime;

namespace Game.Battle.Player
{
	public class PredictionExtraTimeModelUpdater : IUpdater
	{
		private readonly TimeModel _time;

		private readonly PredictionExtraTimeModel _predictionExtraTimeModel;

		public PredictionExtraTimeModelUpdater(TimeModel time, PredictionExtraTimeModel predictionExtraTimeModel)
		{
		}

		public void Update()
		{
		}
	}
}
