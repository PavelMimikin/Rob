using Core.Updater;
using Game.Global.ImprisonmentYears;
using Game.Global.SkinCenter;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockDialogModelUpdater : IUpdater
	{
		private readonly TattooUnlockDialogModel _dialogModel;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel;

		private readonly SkinCenterModel _skinCenterModel;

		private TattooUnlockDialogModel.TattooUnlockDialogState _lastState;

		private int _lastPredictionRevision;

		public TattooUnlockDialogModelUpdater(TattooUnlockDialogModel dialogModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, SkinCenterModel skinCenterModel)
		{
		}

		public void Update()
		{
		}

		private void SyncPredictionsWithModel()
		{
		}

		private void UpdateAward()
		{
		}
	}
}
