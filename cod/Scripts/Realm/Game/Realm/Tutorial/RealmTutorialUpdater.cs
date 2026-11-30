using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Global.UI.Quests;
using Network.Connection;

namespace Game.Realm.Tutorial
{
	public class RealmTutorialUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly RealmModel _realmModel;

		private readonly IRoomConnection _regionUserConnection;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly QuestTutorialView _questTutorialView;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly IRegisterDisposable _registerDisposable;

		private IUpdater[] _updaters;

		private bool _isInitialized;

		public RealmTutorialUpdater(GlobalModel globalModel, RealmModel realmModel, IRoomConnection regionUserConnection, GlobalScreenContent globalScreenContent, QuestTutorialView questTutorialView, GlobalLocalizationKeys globalLocalizationKeys, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void InitializeStep()
		{
		}
	}
}
