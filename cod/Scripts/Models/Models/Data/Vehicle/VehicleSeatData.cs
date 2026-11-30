using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Vehicle
{
	public class VehicleSeatData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003COccupied_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CEntityId_003Ek__BackingField;

		public IPrimitiveData<bool> Occupied
		{
			[CompilerGenerated]
			get
			{
				return _003COccupied_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}
	}
}
