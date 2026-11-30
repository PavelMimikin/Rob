using ClientCore.Time;
using Models.Models.LastSimulatedTickModel;

namespace ClientCore.Prediction.SimulateNewTickUpdater
{
	public class SimulateNewTickUpdater : ISimulateNewTickUpdater
	{
		private readonly PredictionSimulationModel _simulationModel;

		private readonly TimeModel _time;

		private readonly LastSimulatedTickModel _lastSimulatedTickModel;

		public SimulateNewTickUpdater(PredictionSimulationModel simulationModel, TimeModel time, LastSimulatedTickModel lastSimulatedTickModel)
		{
		}

		public void Update()
		{
		}
	}
}
