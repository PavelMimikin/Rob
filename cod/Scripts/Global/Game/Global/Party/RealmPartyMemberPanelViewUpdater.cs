using Core.Updater;
using Game.Common;
using Game.Global.Sectors;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using UI;
using UnityEngine.Localization;

namespace Game.Global.Party
{
	public class RealmPartyMemberPanelViewUpdater : IUpdater
	{
		private readonly PartyMemberModel _memberModel;

		private readonly PartyMemberPanelView _uiView;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly LocationNameViewDescriptions _locationNameViewDescriptions;

		private readonly Text<LocalizedString, string> _settlementDefaultName;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly Text<string> _settlementName;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private readonly string _hiddenInfo;

		public RealmPartyMemberPanelViewUpdater(GlobalModel globalModel, PartyMemberModel memberModel, PartyMemberPanelView uiView, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
