using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog.AppointmentsContainer
{
	public class ClanAppointmentsContainer : MonoBehaviour
	{
		public enum EmptyState
		{
			None = 0,
			EmptyByCount = 1,
			EmptyByState = 2
		}

		[SerializeField]
		private StateElementBase _betsEmptyState;

		[SerializeField]
		private StateElementBase _showdownsEmptyState;

		[field: SerializeField]
		public Transform BetsContainer { get; private set; }

		[field: SerializeField]
		public Transform ShowdownsContainer { get; private set; }

		public void SetBetsEmpty(EmptyState value)
		{
		}

		public void SetShowdownsEmpty(EmptyState value)
		{
		}
	}
}
