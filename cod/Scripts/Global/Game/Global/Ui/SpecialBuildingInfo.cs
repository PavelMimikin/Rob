using System;
using Game.Realm.SettlementBuilding;
using Models.References.SettlementBuilding;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using UnityEngine.UI;

namespace Game.Global.UI
{
	[Serializable]
	public class SpecialBuildingInfo
	{
		[SerializeField]
		private LocalizeStringEvent _buildingName;

		[SerializeField]
		private LocalizeStringEvent _ownerBonusLocalize;

		[SerializeField]
		private LocalizeStringEvent _settlerBonusLocalize;

		[SerializeField]
		private Image _buildingIcon;

		private Variable<float> _ownerLaunderingDirtyCashPerPeriodModifier;

		private Variable<float> _traderDiscount;

		private Variable<float> _bonusRewardProbability;

		private bool _localizationIsInitialized;

		public void SetBuilding(SettlementBuildingViewDescription buildingViewDescription, SettlementBuildingBonusDescription bonus)
		{
		}

		private void InitLocalizationKeys()
		{
		}
	}
}
