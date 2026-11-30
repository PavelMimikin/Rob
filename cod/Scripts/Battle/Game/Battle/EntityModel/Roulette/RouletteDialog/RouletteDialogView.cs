using Game.Global.UI;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteDialogView : MonoBehaviour
	{
		public enum State
		{
			Idle = 0,
			Inventory = 1
		}

		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView InventoryButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView RevokeAllBetsButton { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView InventoryIndicatorView { get; private set; }

		[field: SerializeField]
		public Animation InventoryIndicatorAnimation { get; private set; }

		[field: SerializeField]
		public TMP_Text BetsTimeLeft { get; private set; }

		[field: SerializeField]
		public StateElementBase Phase { get; private set; }

		[field: SerializeField]
		public EnumStateElement<State> DialogState { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerSceneView { get; private set; }

		[field: SerializeField]
		public RouletteSelectionView EmptySelectionView { get; private set; }

		[field: SerializeField]
		public Transform SelectionsContainer { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI TotalBetText { get; private set; }

		[field: SerializeField]
		public GameObject ListOfBetsContainer { get; private set; }

		[field: SerializeField]
		public TextLabel<int, int> ListOfBetsTitle { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI ListOfBets { get; private set; }
	}
}
