using Core;
using Models.References.ClanBattle;
using UnityEngine;

namespace Game.Locations.BuildingDifficulty
{
	public class MapFakeBuildingView : MonoBehaviour
	{
		[field: SerializeField]
		public MapBuildingDescription MapBuildingViewDescription { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<ClanConquestObjectTypeDescription> ClanConquestObject { get; private set; }

		[field: SerializeField]
		public Transform MarkerTip { get; set; }
	}
}
