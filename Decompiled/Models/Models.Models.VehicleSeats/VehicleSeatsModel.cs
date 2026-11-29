using System.Numerics;
using Framework.Core.Collections;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Vehicle;
using Models.Models.VehicleTransform;
using Models.References.Vehicle.Seat;

namespace Models.Models.VehicleSeats;

public class VehicleSeatsModel
{
	private readonly ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> _data;

	private readonly ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> _description;

	private readonly VehicleTransformModel _transform;

	public ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Description => null;

	public VehicleSeatTypeDescription Type { get; }

	public VehicleSeatsModel(ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> data, VehicleSeatTypeDescription type, ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> description, VehicleTransformModel transform)
	{
	}

	public VehicleSeatDescription GetSeatSlotDescription(VehicleSeatSlotDescription slot)
	{
		return null;
	}

	public VehicleSeatSlotDescription GetFreeSeatSlotWithDriverPriority()
	{
		return null;
	}

	public VehicleSeatSlotDescription GetFreePassengerSeatSlot()
	{
		return null;
	}

	public VehicleSeatSlotDescription GetDriverSeatSlot()
	{
		return null;
	}

	public void OccupySlot(VehicleSeatSlotDescription slot, int entityId)
	{
	}

	public void FreeSlot(VehicleSeatSlotDescription slot)
	{
	}

	public bool TryGetSlotEntityId(VehicleSeatSlotDescription slot, out int entityId)
	{
		entityId = default;
		return false;
	}

	public bool CheckSlotOccupied(VehicleSeatSlotDescription slot)
	{
		return false;
	}

	public bool IsHaveFreeSlots()
	{
		return false;
	}

	public void CalculateSeatWorldPosition(VehicleSeatSlotDescription slot, out Vector3 seatWorldPosition, out Quaternion seatWorldOrientation)
	{
		seatWorldPosition = default;
		seatWorldOrientation = default;
	}
}
