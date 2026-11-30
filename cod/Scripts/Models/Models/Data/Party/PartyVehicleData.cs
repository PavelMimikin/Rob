using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;
using Models.References.Vehicle;

namespace Models.Data.Party
{
	public class PartyVehicleData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleTypeDescription> _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CZ_003Ek__BackingField;

		public IPrimitiveData<int> EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<VehicleTypeDescription> Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Z
		{
			[CompilerGenerated]
			get
			{
				return _003CZ_003Ek__BackingField;
			}
		}

		public PartyVehicleData(LocationBoundsModel locationBoundsModel)
		{
		}
	}
}
