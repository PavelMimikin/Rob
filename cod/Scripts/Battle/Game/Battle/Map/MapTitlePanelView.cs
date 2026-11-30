using System;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Battle.Map
{
	[Serializable]
	public class MapTitlePanelView
	{
		private enum LocationType
		{
			City = 0,
			Settlement = 1
		}

		private enum OwnerType
		{
			CanBeOwner = 0,
			NoOwner = 1
		}

		[SerializeField]
		private TextLabel<LocalizedString, string> _locationSettlementDefaultName;

		[SerializeField]
		private TMP_Text _locationSettlementName;

		[SerializeField]
		private TextLabel<string, string> _ownerLabel;

		[SerializeField]
		private LocalizeStringEvent _locationCityName;

		[SerializeField]
		private LocalizeStringEvent _locationCitySubtitle;

		[SerializeField]
		private GameObject _locationCitySubtitleObject;

		[SerializeField]
		private EnumStateElement<LocationType> _locationTypeStateGroup;

		[SerializeField]
		private EnumStateElement<OwnerType> _canBuySettlementState;

		public void SetBattleName(LocalizedString title, LocalizedString subtitle)
		{
		}

		public void SetSettlement(string ownerTag, string settlementName, LocalizedString title, string suffix, string locationOwner, bool canBuySettlement)
		{
		}
	}
}
