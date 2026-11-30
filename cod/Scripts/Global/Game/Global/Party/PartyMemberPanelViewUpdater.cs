using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Sectors;
using Game.Global.Settings;
using Inputs;
using UI;
using UnityEngine.Localization;

namespace Game.Global.Party
{
	public class PartyMemberPanelViewUpdater : IUpdater
	{
		private readonly PartyMemberModel _memberModel;

		private readonly PartyMemberPanelView _uiView;

		private readonly PartyModel _partyModel;

		private readonly INow _now;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly LocationNameViewDescriptions _locationNameViewDescriptions;

		private readonly DeviceId _deviceId;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly bool _isInBattle;

		private readonly Text<string> _settlementName;

		private readonly Text<LocalizedString, string> _settlementDefaultName;

		private readonly IChangeBufferValue<bool> _streamerMode;

		private readonly string _hiddenInfo;

		private long _startTs;

		private int _siblingIndex;

		private bool? _isExist;

		public PartyMemberPanelViewUpdater(GlobalModel globalModel, PartyMemberModel memberModel, PartyMemberPanelView uiView, PartyModel partyModel, INow now, GlobalScreenContent globalScreenContent, bool isInBattle)
		{
		}

		public void Update()
		{
		}

		private bool ShouldDrawMember()
		{
			return false;
		}

		private void UpdateActive()
		{
		}

		private void UpdateColor()
		{
		}

		private void UpdateCheckStatus()
		{
		}

		private void UpdateLeader()
		{
		}

		private void UpdateNickname()
		{
		}

		private void UpdateViewType()
		{
		}

		private IText GetLocationName()
		{
			return null;
		}

		private PartyMemberPanelView.PartyViewType GetState()
		{
			return PartyMemberPanelView.PartyViewType.Default;
		}
	}
}
