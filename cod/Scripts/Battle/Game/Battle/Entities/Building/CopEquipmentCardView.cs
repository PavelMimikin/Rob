using System;
using Game.Battle.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Entities.Building
{
	public class CopEquipmentCardView : MonoBehaviour
	{
		[field: SerializeField]
		public LocalizeStringEvent Title { get; private set; }

		[field: SerializeField]
		public InventoryItemView PrimaryWeapon { get; private set; }

		[field: SerializeField]
		public InventoryItemView SecondaryWeapon { get; private set; }

		[field: SerializeField]
		public InventoryItemView Vest { get; private set; }

		[field: SerializeField]
		public InventoryItemView[] QuickSlots { get; private set; }

		[field: SerializeField]
		public InventoryItemView Car { get; private set; }

		[field: SerializeField]
		public InventoryItemView Helicopter { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(CopEquipCardStatus))]
		public EnumStateElement<CopEquipCardStatus> CardState { get; private set; }

		[field: SerializeField]
		public Image BadgeIcon { get; private set; }

		[field: SerializeField]
		public TextLabel<int, int, bool> BadgesAmountLabel { get; private set; }

		[field: SerializeField]
		public PointerButtonView BadgesButton { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(CopEquipTimerState))]
		public EnumStateElement<CopEquipTimerState> TimerState { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan> Timer { get; private set; }

		[field: SerializeField]
		public PointerButtonView TimerTooltipButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView EquipButton { get; private set; }
	}
}
