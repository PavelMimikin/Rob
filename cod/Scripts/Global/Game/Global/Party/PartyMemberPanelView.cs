using ColorTheme;
using Game.Global.UI;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Party
{
	public class PartyMemberPanelView : MonoBehaviour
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

		public enum PartyViewType
		{
			Default = 0,
			OtherLayer = 1,
			Status = 2,
			Death = 3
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
		public PercentBuffView BuffView;

		[SerializeField]
		[EnumInfo(typeof(PartyMemberLeader))]
		private EnumStateElement<PartyMemberLeader> _leaderState;

		[SerializeField]
		[EnumInfo(typeof(PartyMemberCheckStatus))]
		private EnumStateElement<PartyMemberCheckStatus> _statusState;

		[SerializeField]
		[EnumInfo(typeof(PartyViewType))]
		private EnumStateElement<PartyViewType> _partyViewState;

		[SerializeField]
		private GraphicsPalette[] _colorImages;

		[SerializeField]
		private ColorPartyViewDescription _colorPartyViewDescription;

		[SerializeField]
		private LocalizeStringEvent _locationName;

		[SerializeField]
		private TextMeshProUGUI _nicknameTmp;

		private bool _isOnline;

		private bool _isSameLayer;

		private int _oldColor;

		private bool _isRealm;

		public void SetStatus(PartyMemberCheckStatus status)
		{
		}

		public void SetProgressSettings(bool isVisible, bool isShowProgressTime, ProgressState progressState)
		{
		}

		public void SetLeader(bool isLeader)
		{
		}

		public void SetLocationName(IText locationName)
		{
		}

		public void SetColor(int index)
		{
		}

		public void SetNickname(string nickname)
		{
		}

		public void SetViewState(PartyViewType state)
		{
		}
	}
}
