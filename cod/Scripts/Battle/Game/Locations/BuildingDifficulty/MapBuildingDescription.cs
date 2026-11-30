using System.Collections.Generic;
using Core;
using Game.Battle.Map;
using Game.Battle.Markers;
using Kefir.InspectorAttributes;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.Locations.BuildingDifficulty
{
	[CreateAssetMenu(fileName = "MapBuildingViewDescriptions", menuName = "ScriptableObjects/ViewDescription/MapBuildingViewDescriptions")]
	public class MapBuildingDescription : ScriptableObject
	{
		[field: SerializeField]
		[field: FilterEnumField]
		public MapMarkerType MarkerType { get; private set; }

		[field: SerializeField]
		[field: FilterEnumField]
		public MapMarkerType RaidedMarkerType { get; private set; }

		[field: SerializeField]
		[field: FilterEnumField]
		[field: TooltipIcon("HUD-маркер здания снаружи (Marker), показывается Cop/Robber, пока идёт крупное ограбление этого здания", null)]
		public Marker UiRaidedMarkerType { get; private set; }

		[field: SerializeField]
		public LocalizedString Title { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public LocalizedString SizeDescription { get; private set; }

		[field: SerializeField]
		public List<LocationActivity> LocationActivities { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<InventoryItemDescription>[] Rewards { get; private set; }
	}
}
