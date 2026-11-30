using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog.AppointmentsContainer
{
	public class ClanShowdownLineView : MonoBehaviour
	{
		public enum Actions
		{
			Attack = 0,
			Protect = 1
		}

		public enum VisibleState
		{
			Timer = 0,
			Button = 1,
			Battle = 2
		}

		[SerializeField]
		private StateElementBase _visibleState;

		[SerializeField]
		private StateElementBase _actionState;

		[SerializeField]
		private LocalizeStringEvent _locationCity;

		[SerializeField]
		private LocalizeStringEvent _business;

		[SerializeField]
		private GameObject _loading;

		[field: SerializeField]
		public TextLabel<string, string> ClanName { get; private set; }

		[field: SerializeField]
		public LocalizedDateView Date { get; private set; }

		[field: SerializeField]
		public TextLabel<long> WaitForAppointmentTimer { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Enter { get; private set; }

		[field: SerializeField]
		public TextLabel<long> BattlePreparationPhaseTimer { get; private set; }

		[field: SerializeField]
		public TMP_Text CompetitorsCapacity { get; private set; }

		public void SetVisibleState(VisibleState value)
		{
		}

		public void SetAction(Actions value)
		{
		}

		public void SetCity(LocalizedString title)
		{
		}

		public void SetConquestObject(LocalizedString name)
		{
		}

		public void SetLoading(bool isBattleEnter)
		{
		}
	}
}
