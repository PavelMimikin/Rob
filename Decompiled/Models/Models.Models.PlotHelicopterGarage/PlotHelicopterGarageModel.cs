using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.Models.DescriptionModel;
using Models.Models.PlotHelicopter;
using Models.Models.PlotHelicopterGarageDestroy;
using Models.Models.PlotHelicopterGarageInitialize;
using Models.References;
using Models.References.Plot;

namespace Models.Models.PlotHelicopterGarage;

public class PlotHelicopterGarageModel
{
	private readonly Dictionary<PlotHelicopterSlotDescription, PlotHelicopterModel> _helicopters;

	public DescriptionModel<LocationGarageDescription<PlotHelicopterSlotDescription>> DescriptionModel { get; }

	public PlotHelicopterGarageInitializeModel InitializeModel { get; }

	public PlotHelicopterGarageDestroyModel DestroyModel { get; }

	public IReadOnlyDictionary<PlotHelicopterSlotDescription, PlotHelicopterModel> Helicopters => null;

	public PlotHelicopterGarageModel(ReferenceMapData<PlotHelicopterSlotDescription, PlotHelicopterData> helicoptersData)
	{
	}
}
