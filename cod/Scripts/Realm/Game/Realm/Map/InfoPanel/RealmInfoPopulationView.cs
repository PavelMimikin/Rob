using TMPro;
using UnityEngine;
using Utils.UiState;

namespace Game.Realm.Map.InfoPanel
{
	public class RealmInfoPopulationView : RealmInfoModuleView
	{
		private enum PopulationState
		{
			NoOwner = 0,
			HasOwner = 1,
			Full = 2
		}

		private const string _hiddenCount = "*";

		[SerializeField]
		private TMP_Text _countText;

		[SerializeField]
		private TMP_Text _maxCountText;

		[SerializeField]
		private EnumStateElement<PopulationState> _state;

		public void Set(int count, int maxCount, bool hasOwner)
		{
		}

		public void SetHidden(int maxCount, bool hasOwner)
		{
		}
	}
}
