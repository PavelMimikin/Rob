using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanParticipantLineView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _nickname;

		[SerializeField]
		private TextLabel<int> _reputationPoints;

		[SerializeField]
		private LocalizeStringEvent _rankName;

		[SerializeField]
		private LocalizeStringEvent _rankIcon;

		[SerializeField]
		private StateElementBase _isPlayerState;

		[SerializeField]
		private StateElementBase _selection;

		private string _oldNickname;

		[field: SerializeField]
		public OnlineStatusView OnlineStatus { get; private set; }

		[field: SerializeField]
		public RectTransform ContextMenuContainer { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Menu { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Leave { get; private set; }

		public void SetNickname(string nickname)
		{
		}

		public void SetReputationPoints(int points)
		{
		}

		public void SetRank(LocalizedString rankName, LocalizedString rankIcon)
		{
		}

		public void SetSelect(bool selected)
		{
		}

		public void SetIsPlayer(bool isPlayer)
		{
		}
	}
}
