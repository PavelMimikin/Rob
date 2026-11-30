using Core;
using Models.References.SettlementBuilding;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Realm.SettlementBuilding
{
	public class SettlementBuildingViewDescriptions : ViewDescriptions<SettlementBuildingDescription, SettlementBuildingViewDescription>
	{
		[field: SerializeField]
		public LocalizedString InfoDescription { get; private set; }
	}
}
