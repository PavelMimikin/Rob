using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.BattleCharacter;
using Models.References.Location;
using Models.References.Location.LocationVehiclesSpawnPoints;

namespace Models.Cheats
{
	public static class CheatSpawnVehicleExtensions
	{
		public static ValueTuple<Vector3, Quaternion> CalculateSpawnPosition(CheatSpawnVehicleTransformType transformType, LocationDescription location, BattleCharacterModel battleCharacter, [In][IsReadOnly] ref Vector3 customPosition, [In][IsReadOnly] ref Quaternion customOrientation)
		{
			return default(ValueTuple<Vector3, Quaternion>);
		}

		public static ValueTuple<Vector3, Quaternion> CalculateClosestParkingSpawnPosition(LocationDescription location, BattleCharacterModel battleCharacter)
		{
			return default(ValueTuple<Vector3, Quaternion>);
		}

		private static ValueTuple<Vector3, Quaternion> FindAnyClosestLocationSpawnPoint(LocationDescription location, [In][IsReadOnly] ref Vector3 sourcePosition)
		{
			return default(ValueTuple<Vector3, Quaternion>);
		}

		private static ValueTuple<Vector3, Quaternion, float> FindClosestSpawnPoint(IReadOnlyList<LocationVehicleSpawnPointDescription> points, [In][IsReadOnly] ref Vector3 sourcePosition, [In][IsReadOnly] ref ValueTuple<Vector3, Quaternion, float> progress)
		{
			return default(ValueTuple<Vector3, Quaternion, float>);
		}

		public static ValueTuple<Vector3, Quaternion> CalculateInFrontOfPlayerSpawnPosition(BattleCharacterModel battleCharacter)
		{
			return default(ValueTuple<Vector3, Quaternion>);
		}
	}
}
