using Game.Global.UI;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class BarterDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public RectTransform RecipeParent { get; private set; }

		[field: SerializeField]
		public CompositeButtonView MakeADealButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public InputTextView MakeADealButtonHint { get; private set; }

		[field: SerializeField]
		public InputTextView CloseButtonHint { get; private set; }

		[field: SerializeField]
		public NoWheelScrollRect Scroll { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent Title { get; private set; }
	}
}
