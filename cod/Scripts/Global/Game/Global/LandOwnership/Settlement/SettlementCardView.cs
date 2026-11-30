using Game.Global.UI;
using Game.Realm.SettlementBuilding;
using Models.References.SettlementBuilding;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.LandOwnership.Settlement
{
	public class SettlementCardView : MonoBehaviour
	{
		private enum StateType
		{
			Waiting = 0,
			Ready = 1
		}

		[SerializeField]
		private TextLabel<LocalizedString, string, int> _settlementDefaultName;

		[SerializeField]
		private TextLabel<string> _settlementName;

		[SerializeField]
		private GameObject _active;

		[SerializeField]
		private GameObject _empty;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private EnumStateElement<BuildingBonus> _buildingState;

		[SerializeField]
		private EnumStateElement<StateType> _taxPointState;

		[SerializeField]
		private DateView _taxPointTime;

		[field: SerializeField]
		public SpecialBuildingInfo Info { get; private set; }

		public void SetReadyTaxPoint(bool isActive)
		{
		}

		public void SetTaxPointTime(long time)
		{
		}

		public void SetCard(string settlementName, LocalizedString sectorName, string tierSymbol, int settlementNumber, Sprite settlementSprite)
		{
		}

		public void SetHiddenCard(string hiddenInfo, Sprite settlementSprite)
		{
		}

		public void SetEmpty()
		{
		}

		public void HideBuildingBonus()
		{
		}

		public void ShowBuildingBonus(SettlementBuildingViewDescription settlementBuildingViewDescription, SettlementBuildingBonusDescription bonus)
		{
		}
	}
}
