using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Models.BuildingModel;

namespace Models.Models.WorldBuildings;

public class WorldBuildingsModel
{
	private readonly Dictionary<int, IBuildingModel> _models;

	public ReadOnly.Dictionary<int, IBuildingModel> BuildingDependEntities { get; }

	public void AddModel(int entityId, IBuildingModel model)
	{
	}

	public void RemoveModel(int entityId)
	{
	}
}
