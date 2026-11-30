using ColorTheme;
using Game.Battle.Ui;
using Game.Global.Party;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.Player
{
	public class KeyboardMemberPanelView : MonoBehaviour
	{
		public enum PartyMemberCheckStatus
		{
			None = 0,
			Waiting = 1,
			Ready = 2,
			Cancel = 3
		}

		private enum PartyMemberLeader
		{
			NotLeader = 0,
			Leader = 1
		}

		public enum ProgressState
		{
			Negative = 0,
			Normal = 1
		}

		[SerializeField]
		public HealthBarView HealthBarView;

		[SerializeField]
		public SegmentedHealthBarView ArmorBarView;

		[SerializeField]
		private GameObject _progressTimerHolder;

		[SerializeField]
		[EnumInfo(typeof(ProgressState))]
		private EnumStateElement<ProgressState> _progressTimerState;

		[SerializeField]
		public PartyArrestedTimerView ArrestedTimerView;

		[SerializeField]
		public BarView ProgressTimerView;

		[SerializeField]
		[EnumInfo(typeof(PartyMemberLeader))]
		private EnumStateElement<PartyMemberLeader> _leaderState;

		[SerializeField]
		[EnumInfo(typeof(PartyMemberCheckStatus))]
		private EnumStateElement<PartyMemberCheckStatus> _statusState;

		[SerializeField]
		[EnumInfo(typeof(PartyMemberPanelView.PartyViewType))]
		private EnumStateElement<PartyMemberPanelView.PartyViewType> _partyViewState;

		[SerializeField]
		private GraphicsPalette[] _colorImages;

		[SerializeField]
		private ColorPartyViewDescription _colorPartyViewDescription;

		[SerializeField]
		private TextMeshProUGUI _nicknameTmp;

		private int _oldColor;

		[field: SerializeField]
		[field: EnumInfo(typeof(VoiceChatStatus))]
		public EnumStateElement<VoiceChatStatus> VoiceChatStateView { get; private set; }

		public void SetStatus(PartyMemberCheckStatus status)
		{
		}

		public void SetViewState(PartyMemberPanelView.PartyViewType state)
		{
		}

		public void SetProgressSettings(bool isVisible, bool isShowProgressTime, ProgressState progressState)
		{
		}

		public void SetLeader(bool isLeader)
		{
		}

		public void SetColor(int index)
		{
		}

		public void SetColorSinglePlayer()
		{
		}

		public void SetNickname(string nickname)
		{
		}
	}
}
