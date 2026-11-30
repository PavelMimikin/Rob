using Game.Global.UI.Tooltip;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Battle.VendorTree.Views
{
	public class VendorTreeTooltipView : MonoBehaviour
	{
		[field: SerializeField]
		public ItemTooltipView ItemTooltipView { get; private set; }

		[field: SerializeField]
		public VendorTreeRequirementsView VendorTreeRequirementsView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView UnlockButton { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent UnlockButtonText { get; private set; }

		[field: SerializeField]
		public ClickButtonView CloseTooltipButton { get; private set; }
	}
}
