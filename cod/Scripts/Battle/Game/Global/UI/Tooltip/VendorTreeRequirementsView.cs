using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI.Tooltip
{
	public class VendorTreeRequirementsView : MonoBehaviour
	{
		public enum Condition
		{
			IsMet = 0,
			IsNotMet = 1,
			Empty = 2
		}

		public enum LoadingState
		{
			Loaded = 0,
			Loading = 1
		}

		[SerializeField]
		private GameObject _panel;

		private bool? _isShown;

		[field: SerializeField]
		public EnumStateElement<LoadingState> ItemsLoadingState { get; private set; }

		[field: SerializeField]
		public EnumStateElement<Condition> RequirementBankAccountCondition { get; private set; }

		[field: SerializeField]
		public EnumStateElement<Condition> RequirementNodesCondition { get; private set; }

		[field: SerializeField]
		public EnumStateElement<Condition> TierCondition { get; private set; }

		[field: SerializeField]
		public EnumStateElement<Condition> ItemsCondition { get; private set; }

		[field: SerializeField]
		public VendorTreeRequirementItemView[] Items { get; private set; }

		[field: SerializeField]
		public TextLabel<int> TierConditionDescription { get; private set; }

		public void Show()
		{
		}

		public void Hide()
		{
		}
	}
}
