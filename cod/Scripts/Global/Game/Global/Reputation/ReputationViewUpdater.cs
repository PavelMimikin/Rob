using Core.Updater;
using Game.Global.ImprisonmentYears;
using Game.Global.SkinCenter;
using Models.References.GlobalProgression;

namespace Game.Global.Reputation
{
	public class ReputationViewUpdater : IUpdater
	{
		private readonly ReputationDialogView _view;

		private readonly ReputationDialogModel _dialogModel;

		private readonly ReputationViewModel _reputationViewModel;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel;

		private readonly SkinCenterModel _skinCenterModel;

		private ImprisonmentAwardItemDescription _awardItemDescription;

		private bool _isOwnerAwardItem;

		public ReputationViewUpdater(ReputationDialogView view, ReputationDialogModel dialogModel, ReputationViewModel reputationViewModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, SkinCenterModel skinCenterModel)
		{
		}

		public void Update()
		{
		}
	}
}
