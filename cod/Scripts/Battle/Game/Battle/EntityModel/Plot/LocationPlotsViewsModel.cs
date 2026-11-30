using System;
using System.Collections.Generic;
using Game.Battle.Entities.Plot.Builder;
using Models.References;
using Models.References.Builder;

namespace Game.Battle.EntityModel.Plot
{
	public class LocationPlotsViewsModel
	{
		private readonly Dictionary<PlotSlotDescription, PlotView> _plots;

		private readonly Dictionary<PlotSlotDescription, PlotMainBuildingView> _mainBuildings;

		private readonly Dictionary<PlotSlotDescription, PlotCompoundWallView> _compoundWalls;

		private readonly Dictionary<ValueTuple<OutbuildingSlotDescription, PlotSlotDescription>, LocationPlotOutbuildingViewModel> _outbuildings;

		public bool TryGetPlot(PlotSlotDescription slot, out PlotView view)
		{
			view = null;
			return false;
		}

		public void AddPlot(PlotSlotDescription slot, PlotView view)
		{
		}

		public void RemovePlot(PlotSlotDescription slot)
		{
		}

		public void AddMainBuilding(PlotSlotDescription slotDescription, PlotMainBuildingView view)
		{
		}

		public void RemoveMainBuilding(PlotSlotDescription slotDescription)
		{
		}

		public bool TryGetMainBuilding(PlotSlotDescription plotSlotDescription, out PlotMainBuildingView view)
		{
			view = null;
			return false;
		}

		public bool TryGetOutbuilding(OutbuildingSlotDescription slotDescription, PlotSlotDescription plotSlotDescription, out LocationPlotOutbuildingViewModel result)
		{
			result = null;
			return false;
		}

		public void AddOutbuilding(OutbuildingSlotDescription slotDescription, PlotSlotDescription plotSlotDescription, PlotOutbuildingView view)
		{
		}

		public void RemoveOutbuilding(OutbuildingSlotDescription slotDescription, PlotSlotDescription plotSlotDescription)
		{
		}

		public void AddCompoundWall(PlotSlotDescription slotDescription, PlotCompoundWallView view)
		{
		}

		public void RemoveCompoundWall(PlotSlotDescription slotDescription)
		{
		}

		public bool TryGetCompoundWall(PlotSlotDescription plotSlotDescription, out PlotCompoundWallView plotCompoundWallView)
		{
			plotCompoundWallView = null;
			return false;
		}
	}
}
