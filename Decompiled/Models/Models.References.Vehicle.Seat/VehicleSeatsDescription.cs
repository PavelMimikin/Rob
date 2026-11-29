using System;
using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle.Seat;

[BinarySerializable]
public class VehicleSeatsDescription : MyEnumItem
{
	private ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> _seatsValue;

	public VehicleSeatTypeDescription SeatsType { get; }

	public Lazy<Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription>> SeatsLazy { get; }

	public ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Seats => null;

	public VehicleSeatsDescription(string id, int index, VehicleSeatTypeDescription seatsType, Lazy<Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription>> seatsLazy)
		: base(null, 0)
	{
	}

	public VehicleSeatSlotDescription GetDriverSlot()
	{
		return null;
	}
}
