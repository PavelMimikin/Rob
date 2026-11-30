using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Vehicle.Seat;

namespace Models.Data
{
	public class PartyVehicleExitData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CUsePartyVehicleEnter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CVehicleCharacterPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleSeatSlotDescription> _003CVehicleSeatSlot_003Ek__BackingField;

		public IPrimitiveData<bool> UsePartyVehicleEnter
		{
			[CompilerGenerated]
			get
			{
				return _003CUsePartyVehicleEnter_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> VehicleCharacterPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleCharacterPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<VehicleSeatSlotDescription> VehicleSeatSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSeatSlot_003Ek__BackingField;
			}
		}
	}
}
