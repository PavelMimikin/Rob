using Core;
using Models.References.Building;
using Models.References.ClanBattle;
using UnityEngine;

namespace Game.Locations.BuildingDifficulty
{
	public class MapBuildingView : MonoBehaviour
	{
		[field: SerializeField]
		public MapBuildingDescription MapBuildingViewDescription { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<ClanConquestObjectTypeDescription> ClanConquestObject { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<LocationBuildingDescription> Building { get; set; }

		[field: SerializeField]
		public Vector3 MarkerTip { get; set; }
	}
}
