using Game.Battle.Ui;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Battle.Inventory
{
	public class InventoryDialogHeaderView : MonoBehaviour
	{
		[Header("---Main Container Content---")]
		[SerializeField]
		private LocalizeStringEvent _mainHeader;

		[Header("---Additional Container Content---")]
		[SerializeField]
		private LocalizeStringEvent _additionalHeader;

		[field: SerializeField]
		public MinSecTimerView Timer { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> TotalCost { get; private set; }

		[field: SerializeField]
		public PointerButtonView TooltipButtonView { get; private set; }

		[field: SerializeField]
		public RectTransform TooltipParent { get; private set; }

		private void OnEnable()
		{
		}

		public void SetHeader(LocalizedString mainHeader)
		{
		}

		public void SetAdditionalHeader(LocalizedString additionalHeader)
		{
		}
	}
}
