using ClientCore.Prediction.BattleInputDataModel;
using ClientCore.Prediction.PredictedInputsModel;

namespace ClientCore.Prediction.PredictedInputsModelUpdater
{
	public class PredictedInputsModelUpdater : IPredictedInputsModelUpdater
	{
		private readonly IBattleInputDataModel _inputDataModel;

		private readonly IPredictedInputsModel _predictedInputsModel;

		public PredictedInputsModelUpdater(IBattleInputDataModel inputDataModel, IPredictedInputsModel predictedInputsModel)
		{
		}

		public void Update()
		{
		}
	}
}
