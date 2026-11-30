using UnityEngine;
using Utils.UiState;

namespace Game.Battle.LocationEvents
{
	public class LocationEventCargoContainerView : MonoBehaviour
	{
		private enum ContainerState
		{
			InActive = 0,
			CanLooting = 1,
			Looted = 2
		}

		[Tooltip("Группа для переключения состояния объекта. InActive (index = 0) - ивента не запущен, CanLooting (index = 1) - ивент запущен, можно лутать, Looted (index = 2) - груз залутан")]
		[SerializeField]
		private StateGroup _stateGroup;

		public StateGroup CargoContainerStateGroup
		{
			get
			{
				return null;
			}
		}
	}
}
