using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.FeatureToggles;
using Game.Realm.Map.InfoPanel.Model;
using Game.Realm.Sectors;
using Game.Shared;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly InfoPanelDialogModel _dialogModel;

		private readonly RealmInfoPanelDialogView _view;

		private readonly RealmModel _realmModel;

		private readonly FeatureTogglesScriptableObject _featureToggles;

		public InfoPanelDialogUpdater(RealmModel realmModel, GlobalModel globalModel, RealmScreenContent realmScreenContent, GlobalScreenContent globalScreenContent, RealmGridView realmGridView, Transform dialogContainer, IRegisterDisposable registerDisposable, InputActions inputActions, InputHandlersManager inputHandlersManager, NetworkStatusModel networkStatusModel, IRoomConnections roomConnections)
		{
		}

		public void Update()
		{
		}
	}
}
