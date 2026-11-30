using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Clan.ClanSearch
{
	public class ClanSearchLineView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _selectionState;

		[SerializeField]
		private StateGroup _requestState;

		[SerializeField]
		private StateGroup _pointState;

		[SerializeField]
		private TextMeshProUGUI _participantsCount;

		[SerializeField]
		private TextLabel<int> _reputationPoints;

		[SerializeField]
		private LocalizeStringEvent _status;

		[SerializeField]
		private TextMeshProUGUI _statusText;

		[SerializeField]
		private LocalizeStringEvent _language;

		[field: SerializeField]
		public ClanEmblemView Emblem { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Select { get; private set; }

		[field: SerializeField]
		public TextLabel<string, string> ClanName { get; private set; }

		public void SetParticipantsCount(int count, int max)
		{
		}

		public void SetStatus(LocalizedString status, Color color, bool isRequestSent)
		{
		}

		public void SetLanguage(LocalizedString language)
		{
		}

		public void SetPoints(int value)
		{
		}

		public void SetSelected(bool selected)
		{
		}

		public void SetRequestSent(bool selected)
		{
		}
	}
}
