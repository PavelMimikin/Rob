using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Door;

namespace Models.Data.Settlement.Doors
{
	public class DatabaseDoorData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<DoorStateDescription> _003CState_003Ek__BackingField;

		public IPrimitiveData<DoorStateDescription> State
		{
			[CompilerGenerated]
			get
			{
				return _003CState_003Ek__BackingField;
			}
		}
	}
}
