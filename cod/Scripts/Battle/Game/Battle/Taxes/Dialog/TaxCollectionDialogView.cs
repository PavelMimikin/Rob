using System.Collections.Generic;
using Game.Battle.Taxes.Dialog.Elements;
using Game.Global;
using TMPro;
using UI;
using UnityEngine;

namespace Game.Battle.Taxes.Dialog
{
	public class TaxCollectionDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public List<TabView<TaxType>> NavigationTabs { get; private set; }

		[field: SerializeField]
		public ClickableButtonWithLoadingView Take { get; private set; }

		[field: SerializeField]
		public ClickButtonView CloseBackgroundButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public SettlementOwnerPanelView SettlementOwnerView { get; private set; }

		[field: SerializeField]
		public ClanOwnerPanelView ClanOwnerView { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI TaxCollectedLabel { get; private set; }

		[field: SerializeField]
		public GameObject ErrorNotificationPanel { get; private set; }

		[field: SerializeField]
		public GameObject TipNotificationPanel { get; private set; }

		[field: SerializeField]
		public TaxCollectionDialogStates States { get; private set; }

		[field: Header("Tooltip")]
		[field: SerializeField]
		public PointerButtonView TooltipButtonView { get; private set; }

		[field: SerializeField]
		public RectTransform TooltipHoverRect { get; private set; }
	}
}
