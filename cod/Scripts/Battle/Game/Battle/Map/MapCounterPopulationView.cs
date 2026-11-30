using TMPro;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Map
{
	public class MapCounterPopulationView : MonoBehaviour
	{
		private enum PopulationCounterState
		{
			Available = 0,
			Unavailable = 1
		}

		[SerializeField]
		private TMP_Text _countText;

		[SerializeField]
		private TMP_Text _maxCountText;

		[SerializeField]
		private StateGraphicColor _populationCounterState;

		private int _populationCount;

		public void SetPopulationCounterLabel(int count, int amount)
		{
		}

		private void SetPopulationCounterState(PopulationCounterState state)
		{
		}
	}
}
