using Game.Realm.SettlementBuilding;
using Models.References.SettlementBuilding;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace Game.Realm.Map.InfoPanel.View.Module
{
	public class RealmInfoBonusView : RealmInfoModuleView
	{
		[SerializeField]
		private LocalizeStringEvent _settlerBonusLocalize;

		private Variable<float> _traderDiscount;

		private Variable<float> _bonusRewardProbability;

		private Variable<int> _sellingBonus;

		private bool _localizationIsInitialized;

		public void SetLocalize(LocalizedString localizedString)
		{
		}

		public void SetBuilding(SettlementBuildingViewDescription buildingViewDescription, SettlementBuildingBonusDescription bonus)
		{
		}

		public void SetSellingBonus(LocalizedString localizedString, int bonus)
		{
		}

		private void InitLocalizationKeys()
		{
		}
	}
}
