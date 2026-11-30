using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.KinematicObject;

namespace Models.Data
{
	public class KinematicObjectsControllerData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<KinematicObjectMovementStateDescription> _003CState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CStateChangeOverTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CStateChangeCooldownOverTs_003Ek__BackingField;

		public IPrimitiveData<KinematicObjectMovementStateDescription> State
		{
			[CompilerGenerated]
			get
			{
				return _003CState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> StateChangeOverTs
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChangeOverTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> StateChangeCooldownOverTs
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChangeCooldownOverTs_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerData(KinematicObjectsControllerDescription description)
		{
		}

		public KinematicObjectsControllerData(KinematicObjectsControllerDescription description, IPrimitiveData<KinematicObjectMovementStateDescription> state)
		{
		}
	}
}
