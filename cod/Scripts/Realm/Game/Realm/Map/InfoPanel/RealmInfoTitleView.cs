using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Realm.Map.InfoPanel
{
	public class RealmInfoTitleView : RealmInfoModuleView
	{
		private enum TitleType
		{
			Location = 0,
			Settlement = 1,
			Sector = 2,
			Building = 3
		}

		private enum SettlementNameType
		{
			Default = 0,
			Custom = 1
		}

		[SerializeField]
		private LocalizeStringEvent _title;

		[SerializeField]
		private TextLabel<LocalizedString, string> _settlementDefaultName;

		[SerializeField]
		private TMP_Text _settlementCustomName;

		[SerializeField]
		private EnumStateElement<TitleType> _titleTypeState;

		[SerializeField]
		private EnumStateElement<SettlementNameType> _settlementNameType;

		[SerializeField]
		private Image _buildingImage;

		public void SetLocation(LocalizedString name)
		{
		}

		public void SetSector(LocalizedString name)
		{
		}

		public void SetSettlement(LocalizedString name, string number)
		{
		}

		public void SetSettlement(string settlementName)
		{
		}

		public void SetBuilding(LocalizedString name, Sprite icon)
		{
		}
	}
}
