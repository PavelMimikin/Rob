using System;
using System.Collections.Generic;
using Models.Models.PrimitiveModel;
using Models.Models.WorldEntities;
using Models.References.Location;
using Models.References.Location.LocationPlotSpotsPresets;

namespace Models.Models.LocationPlotSpots
{
	public class LocationPlotSpotsModel
	{
		private readonly IPrimitiveModel<int> _spotsPresetIndex;

		private readonly System.Random _random;

		private readonly List<int> _spotIndexes;

		private readonly Dictionary<int, int> _listIndexes;

		private readonly HashSet<int> _lockedSpots;

		private LocationPlotSpotsPreset _preset;

		private int _freeSpotsCount;

		private WorldEntitiesModel _worldEntitiesModel;

		private IReadOnlyList<int> _entityIdBySpotIndex;

		public int SpotsCount { get; private set; }

		public bool IsInited
		{
			get
			{
				return false;
			}
		}

		public LocationPlotSpotsModel(IPrimitiveModel<int> spotsPresetIndex)
		{
		}

		public void Init(LocationDescription location)
		{
		}

		public bool IsSpotOccupied(int spotIndex)
		{
			return false;
		}

		public void RegisterFreeSpotsPanels(WorldEntitiesModel worldEntitiesModel, LocationDescription location)
		{
		}

		public void OccupySpot(int spotIndex)
		{
		}

		public void ReleaseSpot(int spotIndex)
		{
		}

		private void AddUnlockBuilderPanel(int spotIndex)
		{
		}

		private void RemoveUnlockBuilderPanel(int spotIndex)
		{
		}

		public int GetEmptySpotIndex()
		{
			return 0;
		}

		public PlotSpotOrientedPoint GetSpot(int spotIndex)
		{
			return null;
		}

		public bool IsSpotLocked(int spotIndex)
		{
			return false;
		}

		public void LockSpot(int spotIndex)
		{
		}

		public void UnlockSpot(int spotIndex)
		{
		}

		private void Swap(int firstIndex, int secondIndex)
		{
		}
	}
}
