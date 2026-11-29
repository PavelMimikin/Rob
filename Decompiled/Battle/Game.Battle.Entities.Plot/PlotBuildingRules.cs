using Game.Battle.EntityModel.Player;
using Models.Models.BattleCharacter;
using Models.Models.Plot;
using Models.Models.WorldEntities;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.Entities.Plot;

public static class PlotBuildingRules
{
	public static (Vector3, Quaternion) GetPlotRentSignPoint(OrientedPoint spotPoint)
	{
		return default;
	}

	public static (Vector3, Quaternion) GetPlotRentMarkerPoint(OrientedPoint spotPoint)
	{
		return default;
	}

	public static bool CharacterIsInsideEnemyPlot(BattleModel battleModel, BattleCharacterModel character)
	{
		return false;
	}

	public static PlotModel GetCurrentPlotModelWithCharacter(BattleCharacterModel character, BattleModel battleModel, PlotModel prevModel)
	{
		return null;
	}

	public static bool TryGetPlotWithCharacter(WorldEntitiesModel worldEntitiesModel, BattleCharacterModel character, out PlotModel plotModel)
	{
		plotModel = null;
		return false;
	}

	public static bool IsPlayerInOwnBase(PlayerEntityModel player)
	{
		return false;
	}
}
