using ClientCore.DataTickModel;
using ClientCore.Time;
using Models.Models.LastSimulatedTickModel;

namespace ClientCore.Prediction.SimulatePreviousTicksUpdater
{
	public class SimulatePreviousTicksUpdater : ISimulatePreviousTicksUpdater
	{
		private readonly IDataTickModel _dataTickModel;

		private readonly PredictionSimulationModel _simulationModel;

		private readonly TimeModel _time;

		private readonly LastSimulatedTickModel _lastSimulatedTickModel;

		public SimulatePreviousTicksUpdater(IDataTickModel dataTickModel, PredictionSimulationModel simulationModel, TimeModel time, LastSimulatedTickModel lastSimulatedTickModel)
		{
		}

		public void Update()
		{
		}
	}
}
