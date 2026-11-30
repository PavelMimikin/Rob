using ColorTheme;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Party.Dialog
{
	public class PartyPlayerLineView : MonoBehaviour
	{
		public enum PartyMemberCheckStatus
		{
			Context = 0,
			Waiting = 1,
			Ready = 2,
			Cancel = 3,
			Leave = 4,
			Empty = 5
		}

		public enum NicknameState
		{
			You = 0,
			InParty = 1,
			Invited = 2,
			Empty = 3
		}

		public enum FrameState
		{
			Disabled = 0,
			Enabled = 1
		}

		[SerializeField]
		private StateGroup statusStateGroup;

		[SerializeField]
		private StateGroup frameStateGroup;

		[SerializeField]
		private GraphicsPalette colorDecor;

		[SerializeField]
		private GraphicsPalette colorIcon;

		[SerializeField]
		private GraphicsPalette namePalette;

		[SerializeField]
		private ColorPartyViewDescription colorPartyViewDescription;

		private int _index;

		[field: SerializeField]
		public TextLabel<string, string> Nickname { get; private set; }

		[field: SerializeField]
		public GameObject LeadMarker { get; private set; }

		[field: SerializeField]
		public ClickButtonView LeaveButtonView { get; private set; }

		[field: SerializeField]
		public ClickButtonView ContextButtonView { get; private set; }

		[field: SerializeField]
		public StateGroup ActiveStateGroup { get; private set; }

		public void SetStatusState(PartyMemberCheckStatus state)
		{
		}

		public void SetNicknameState(NicknameState state)
		{
		}

		public void SetFrameState(FrameState state)
		{
		}

		public void SetColorIndex(int index)
		{
		}
	}
}
