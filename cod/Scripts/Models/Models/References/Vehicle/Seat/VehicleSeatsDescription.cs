using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle.Seat
{
	[BinarySerializable]
	public class VehicleSeatsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly VehicleSeatTypeDescription _003CSeatsType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription>> _003CSeatsLazy_003Ek__BackingField;

		private ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> _seatsValue;

		public VehicleSeatTypeDescription SeatsType
		{
			[CompilerGenerated]
			get
			{
				return _003CSeatsType_003Ek__BackingField;
			}
		}

		public Lazy<Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription>> SeatsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CSeatsLazy_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Seats
		{
			get
			{
				return null;
			}
		}

		public VehicleSeatsDescription(string id, int index, VehicleSeatTypeDescription seatsType, Lazy<Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription>> seatsLazy)
			: base(null, 0)
		{
		}

		public VehicleSeatSlotDescription GetDriverSlot()
		{
			return null;
		}
	}
}
