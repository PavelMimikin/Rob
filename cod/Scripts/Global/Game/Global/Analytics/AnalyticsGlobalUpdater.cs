using Core.Updater;
using Game.Global.ImprisonmentYears;
using Game.Global.UserInited;
using GameStates;

namespace Game.Global.Analytics
{
	public class AnalyticsGlobalUpdater : IUpdater
	{
		private readonly AnalyticsGlobalModel _analyticsGlobalModel;

		private readonly AuthorizationInfo _authorizationInfo;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel;

		private readonly IInitedModel _userInitedModel;

		private string _uid;

		private int? _currentLevel;

		public AnalyticsGlobalUpdater(AnalyticsGlobalModel analyticsGlobalModel, AuthorizationInfo authorizationInfo, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, IInitedModel userInitedModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateUserId()
		{
		}

		private void UpdateCurrentLevel()
		{
		}
	}
}
