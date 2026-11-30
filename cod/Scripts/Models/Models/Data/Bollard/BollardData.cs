using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.KinematicObject;

namespace Models.Data.Bollard
{
	public class BollardData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<KinematicObjectMovementStateDescription> _003CState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCooldownTs_003Ek__BackingField;

		public IPrimitiveData<KinematicObjectMovementStateDescription> State
		{
			[CompilerGenerated]
			get
			{
				return _003CState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CooldownTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldownTs_003Ek__BackingField;
			}
		}
	}
}
