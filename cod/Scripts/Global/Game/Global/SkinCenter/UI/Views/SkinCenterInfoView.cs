using Models.References.Inventory;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.SkinCenter.UI.Views
{
	public class SkinCenterInfoView : SkinCenterContainerView
	{
		public enum Availability
		{
			Available = 0,
			Imprisonment = 1,
			Achievement = 2
		}

		[field: Header("Top")]
		[field: SerializeField]
		public EnumStateElement<RarityItem> Rare { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent Name { get; private set; }

		[field: SerializeField]
		public ClickButtonView ReputationButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView BuyFor { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> Currency { get; private set; }

		[field: SerializeField]
		public TextLabel<int> ImprisonmentRequirement { get; private set; }

		[field: SerializeField]
		public TextLabel<int, int> AchievementRequirement { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI AchievementDescriptionLabel { get; private set; }

		[field: SerializeField]
		public Image AchievementIcon { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView ImprisonmentContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView AchievementContainer { get; private set; }

		[field: SerializeField]
		public EnumStateElement<Availability> AvailabilityState { get; private set; }

		[field: SerializeField]
		public GameObject AchievementProgressContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView BuyForContainer { get; private set; }

		[field: SerializeField]
		public SkinCenterTattooInfoView TattooInfoView { get; private set; }
	}
}
