using Game.Global.FeatureToggles;
using Game.Realm.Map.InfoPanel.View.Module;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Realm.Map.InfoPanel
{
	public class RealmInfoPanelDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }

		[field: Header("Top Modules")]
		[field: TooltipIcon("Заголовок", null)]
		[field: SerializeField]
		public RealmInfoTitleView Title { get; private set; }

		[field: TooltipIcon("Количество жителей внутри поселения", null)]
		[field: SerializeField]
		public RealmInfoPopulationView PopulationView { get; private set; }

		[field: TooltipIcon("Основное описание выбранного объекта", null)]
		[field: SerializeField]
		public RealmInfoDescriptionView Description { get; private set; }

		[field: TooltipIcon("Преимущества локации", null)]
		[field: SerializeField]
		public RealmInfoBonusView[] BuildingBonusViews { get; private set; }

		[field: TooltipIcon("Описание крышующего синдиката", null)]
		[field: SerializeField]
		public RealmInfoProtectView Protect { get; private set; }

		[field: TooltipIcon("Покупка поселения/отображение владельца", null)]
		[field: SerializeField]
		public RealmInfoSettlementOwnerView InfoSettlementOwner { get; private set; }

		[field: TooltipIcon("Кнопка входа в поселения (соло/пати)", null)]
		[field: SerializeField]
		public RealmInfoTwoButtonsEnterView TwoButtonsEnter { get; private set; }

		[field: TooltipIcon("Кнопка входа в многослойные локации с нотификацией", null)]
		[field: SerializeField]
		public ClickableButtonWithLoadingView ButtonEnter { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(PlaytestVisitCityMode))]
		public EnumStateElement<PlaytestVisitCityMode> ButtonEnterPlaytestState { get; private set; }

		[field: TooltipIcon("Кнопка входа в локацию в соло-режиме (заменяет ButtonEnter, когда игрок не в пати; логика полностью совпадает с ButtonEnter)", null)]
		[field: SerializeField]
		public ClickableButtonWithLoadingView ButtonEnterSolo { get; private set; }

		[field: TooltipIcon("Панель бонусов соло/дуо-режима (уровень известности, шанс лута)", null)]
		[field: SerializeField]
		public RealmInfoPartyBonusView PartyBonus { get; private set; }

		[field: TooltipIcon("Кнопка входа в тюрьму", null)]
		[field: SerializeField]
		public ClickButtonView PrisonEnter { get; private set; }

		[field: SerializeField]
		public EnumStateElement<LocationCity> LocationCityDescription { get; private set; }

		[field: SerializeField]
		public RealmInfoDescriptionView AttentionPanel { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ComplainButton { get; private set; }
	}
}
