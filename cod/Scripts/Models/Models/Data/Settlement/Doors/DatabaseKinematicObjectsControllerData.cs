using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.KinematicObject;

namespace Models.Data.Settlement.Doors
{
	public class DatabaseKinematicObjectsControllerData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<KinematicObjectMovementStateDescription> _003CState_003Ek__BackingField;

		public IPrimitiveData<KinematicObjectMovementStateDescription> State
		{
			[CompilerGenerated]
			get
			{
				return _003CState_003Ek__BackingField;
			}
		}
	}
}
