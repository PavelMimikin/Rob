using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Battle.Map
{
	public class MapEventPanelView : MonoBehaviour
	{
		private enum State
		{
			Empty = 0,
			InProgress = 1
		}

		[SerializeField]
		private LocalizeStringEvent _noEventDescription;

		[SerializeField]
		private LocalizeStringEvent _eventNameText;

		[SerializeField]
		private LocalizeStringEvent _eventDescriptionText;

		[SerializeField]
		private TMP_Text _eventDescriptionTMPText;

		[SerializeField]
		private TextMeshProUGUI _eventTimerText;

		[SerializeField]
		private StateGroup _eventState;

		[SerializeField]
		private List<GameObject> _eventPanels;

		private LocalizedString _eventDescriptionAdditiveParam;

		private void Awake()
		{
		}

		public void SetVisible(bool isVisible)
		{
		}

		private void ApplyStateToSkipItOnAwake()
		{
		}

		private void SetEventPanelsActive(bool isActive)
		{
		}

		public void SetNoEventDescription(LocalizedString noEventDescription)
		{
		}

		public void SetEventDescription(LocalizedString eventName, LocalizedString eventDescription)
		{
		}

		public void UpdateTimer(long time)
		{
		}

		public void AddEventDescriptionAdditiveParam(LocalizedString eventDescriptionAdditiveParam)
		{
		}

		private void TryUpdateEventDescriptionWithLocalizedParam(string arg0)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
