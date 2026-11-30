using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Game.Realm.Map.Selection;
using Models.References;
using Models.References.Location;
using Models.References.Realm;
using Models.References.SettlementBuilding;
using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmGridView : MonoBehaviour
	{
		[TupleElementNames(new string[] { "sectors", "locations" })]
		private readonly Dictionary<Vector2Int, ValueTuple<int[], int[]>> _worldZones;

		private readonly Dictionary<LocationDescription, RealmLocationView> _realmLocationViews;

		private readonly Dictionary<SectorDescription, RealmSectorCenterView> _sectorCenterLocationViews;

		private readonly Dictionary<SectorDescription, RealmCellsView> _realmSectorViewsByDescription;

		[field: SerializeField]
		public RealmSelectionCellView RealmSelectionCellView { get; private set; }

		[field: SerializeField]
		public RealmSelectionCellView RealmHoverCellView { get; private set; }

		[field: SerializeField]
		public List<RealmCellsView> RealmSectorViews { get; private set; }

		[field: SerializeField]
		public List<RealmDottedLineView> RealmDottedLineViews { get; private set; }

		[field: SerializeField]
		public RealmBurnCellsView BurnView { get; private set; }

		[field: SerializeField]
		public List<RealmAdditionalSelection> AdditionalSelectionViews { get; private set; }

		[field: SerializeField]
		public Transform AlwaysVisibleCanvas { get; private set; }

		[field: SerializeField]
		public List<RealmSectorRoadView> Roads { get; private set; }

		[field: SerializeField]
		public float RightOffsetNormalized { get; private set; }

		[field: SerializeField]
		public List<RealmLocationView> RealmLocations { get; private set; }

		[field: SerializeField]
		public List<RealmSectorCenterView> SectorCenterViews { get; private set; }

		[field: SerializeField]
		[field: HideInInspector]
		public List<RealmWorldCell> WorldCells { get; private set; }

		private ReadOnlyEnum<SectorDescription> SectorDescriptionsEnum
		{
			get
			{
				return null;
			}
		}

		public RealmCellsView GetSector(SectorDescription description)
		{
			return null;
		}

		public bool TryGetSector(SectorDescription description, out RealmCellsView view)
		{
			view = null;
			return false;
		}

		public RealmSectorCenterView GetSectorCenter(SectorDescription description)
		{
			return null;
		}

		public bool TryGetSectorCenter(SectorDescription description, out RealmSectorCenterView view)
		{
			view = null;
			return false;
		}

		public RealmLocationView GetLocation(LocationDescription description)
		{
			return null;
		}

		public RealmSelection GetNearestCameraSector(RealmSelection prioryRealmSelection, Camera camera)
		{
			return null;
		}

		public bool TryGetSelection(Vector2 screenPosition, Camera camera, out RealmSelection selection)
		{
			selection = null;
			return false;
		}

		private void OnEnable()
		{
		}

		private bool TryGetSectorCenter(Vector2Int worldCoords, out SectorDescription sectorDescription)
		{
			sectorDescription = null;
			return false;
		}

		private bool TryGetSettlement(Vector2Int worldCoords, out SectorDescription sectorDescription, out SettlementDescription settlementDescription)
		{
			sectorDescription = null;
			settlementDescription = null;
			return false;
		}

		private bool TryGetLocation(Vector2Int worldCoords, out LocationDescription sectorDescription)
		{
			sectorDescription = null;
			return false;
		}

		private bool TryGetBuilding(Vector2Int worldCoords, out SettlementBuildingDescription buildingDescription, out SectorDescription sectorDescription)
		{
			buildingDescription = null;
			sectorDescription = null;
			return false;
		}
	}
}
