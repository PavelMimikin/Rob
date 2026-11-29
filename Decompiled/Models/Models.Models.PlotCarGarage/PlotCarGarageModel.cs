using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.Models.DescriptionModel;
using Models.Models.PlotCarGarageDestroy;
using Models.Models.PlotCarGarageInitialize;
using Models.Models.PlotCarModel;
using Models.References;
using Models.References.Plot;

namespace Models.Models.PlotCarGarage;

public class PlotCarGarageModel
{
	private readonly Dictionary<PlotCarSlotDescription, IPlotCarModel> _cars;

	public DescriptionModel<LocationGarageDescription<PlotCarSlotDescription>> DescriptionModel { get; }

	public PlotCarGarageInitializeModel InitializeModel { get; }

	public PlotCarGarageDestroyModel DestroyModel { get; }

	public IReadOnlyDictionary<PlotCarSlotDescription, IPlotCarModel> Cars => null;

	public PlotCarGarageModel(ReferenceMapData<PlotCarSlotDescription, PlotCarData> carsData)
	{
	}
}
