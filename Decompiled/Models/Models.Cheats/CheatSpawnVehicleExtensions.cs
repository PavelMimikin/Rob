using System.Collections.Generic;
using System.Numerics;
using Models.Models.BattleCharacter;
using Models.References.Location;
using Models.References.Location.LocationVehiclesSpawnPoints;

namespace Models.Cheats;

public static class CheatSpawnVehicleExtensions
{
	public static (Vector3, Quaternion) CalculateSpawnPosition(CheatSpawnVehicleTransformType transformType, LocationDescription location, BattleCharacterModel battleCharacter, in Vector3 customPosition, in Quaternion customOrientation)
	{
		return default;
	}

	public static (Vector3, Quaternion) CalculateClosestParkingSpawnPosition(LocationDescription location, BattleCharacterModel battleCharacter)
	{
		return default;
	}

	private static (Vector3, Quaternion) FindAnyClosestLocationSpawnPoint(LocationDescription location, in Vector3 sourcePosition)
	{
		return default;
	}

	private static (Vector3, Quaternion, float) FindClosestSpawnPoint(IReadOnlyList<LocationVehicleSpawnPointDescription> points, in Vector3 sourcePosition, in (Vector3, Quaternion, float) progress)
	{
		return default;
	}

	public static (Vector3, Quaternion) CalculateInFrontOfPlayerSpawnPosition(BattleCharacterModel battleCharacter)
	{
		return default;
	}
}
