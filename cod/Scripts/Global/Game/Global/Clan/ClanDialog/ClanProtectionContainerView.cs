using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanProtectionContainerView : MonoBehaviour
	{
		public enum ClanProtectionState
		{
			Complete = 0,
			Time = 1,
			Hide = 2
		}

		[SerializeField]
		private StateGroup _hasLinesState;

		[SerializeField]
		[EnumInfo(typeof(ClanProtectionState))]
		private EnumStateElement<ClanProtectionState> _timeState;

		[field: SerializeField]
		public TextMeshProUGUI ConquestObjectsCount { get; private set; }

		[field: SerializeField]
		public TextLabel<int> LaunderingSpeed { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI ConquestSectorsCount { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI TaxInfo { get; private set; }

		[field: SerializeField]
		public Transform Container { get; private set; }

		public void SetHasLines(bool value)
		{
		}

		public void SetShowTime(ClanProtectionState value)
		{
		}
	}
}
