using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Models.EntityIdGenerator;
using Models.References.Builder;
using Models.References.Plot;

namespace Models.Utils.Extensions
{
	public static class PlotGarageExtensions
	{
		public static GarageEntityIds<TPlotVehicleSlotDescription> BuildEntityIds<TPlotVehicleSlotDescription>(IEntityIdGenerator entityIdGenerator, ReadOnlyEnum<TPlotVehicleSlotDescription> slotDescriptions) where TPlotVehicleSlotDescription : class, IEnumItem
		{
			return null;
		}

		public static LocationGarageDescription<TPlotVehicleSlotDescription> BuildLocationDescription<TPlotVehicleSlotDescription>(PlotGarageDescription<TPlotVehicleSlotDescription> plotGarageDescription, GarageEntityIds<TPlotVehicleSlotDescription> entityIds, Vector3 worldPosition, Quaternion worldOrientation) where TPlotVehicleSlotDescription : class, IEnumItem
		{
			return null;
		}

		private static Dictionary<TPlotVehicleSlotDescription, LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> BuildLocationVehicleSlots<TPlotVehicleSlotDescription>(IReadOnlyDictionary<TPlotVehicleSlotDescription, PlotGarageSlotDescription> plotVehicleSlotDescriptions, IReadOnlyDictionary<TPlotVehicleSlotDescription, int> slotIds, Vector3 worldPosition, Quaternion worldOrientation)
		{
			return null;
		}
	}
}
