using System;
using Core.Updater;
using Game.Global.ImprisonmentYears;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Models.References.Character.Customizer;

namespace Game.Global.Reputation.Updaters
{
	public class ReputationNewAwardModelUpdater : IUpdater
	{
		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears;

		private readonly ReputationDialogModel _reputationDialogModel;

		private readonly Func<SkinCenterModel> _skinCenterModelProvider;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly ReputationNewAwardModel _newAwardModel;

		private int _lastImprisonmentYears;

		private bool _wasReputationDialogVisible;

		private CharacterSexDescription _lastSex;

		public ReputationNewAwardModelUpdater(IImprisonmentYearsReadonlyModel imprisonmentYears, ReputationDialogModel reputationDialogModel, Func<SkinCenterModel> skinCenterModelProvider, PlayerPrefsModel playerPrefsModel, ReputationNewAwardModel newAwardModel)
		{
		}

		public void Update()
		{
		}

		private void Recompute(CharacterSexDescription sex)
		{
		}
	}
}
