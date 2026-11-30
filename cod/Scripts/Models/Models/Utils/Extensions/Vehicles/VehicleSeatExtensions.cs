using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.VehicleSeats;
using Models.References.Vehicle.Seat;

namespace Models.Utils.Extensions.Vehicles
{
	public static class VehicleSeatExtensions
	{
		public static void CalculateSeatWorldPosition(VehicleSeatDescription seatDescription, Vector3 vehiclePivotPosition, Quaternion vehiclePivotOrientation, out Vector3 seatWorldPosition, out Quaternion seatWorldOrientation)
		{
			seatWorldPosition = default(Vector3);
			seatWorldOrientation = default(Quaternion);
		}

		public static bool TryGetDriver(ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters, VehicleSeatsModel seats, out BattleCharacterModel driver)
		{
			driver = null;
			return false;
		}
	}
}
