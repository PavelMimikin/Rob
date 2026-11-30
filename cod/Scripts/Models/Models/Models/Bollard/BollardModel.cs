using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data.Bollard;
using Models.References.Bollard;
using Models.References.KinematicObject;

namespace Models.Models.Bollard
{
	public class BollardModel
	{
		private readonly IPrimitiveData<KinematicObjectMovementStateDescription> _state;

		private readonly IPrimitiveData<long> _cooldownTs;

		[CompilerGenerated]
		private readonly LocationBollardDescription _003CDescription_003Ek__BackingField;

		public LocationBollardDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public KinematicObjectMovementStateDescription State
		{
			get
			{
				return null;
			}
		}

		public long CooldownTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public BollardModel(BollardData data, LocationBollardDescription description)
		{
		}
	}
}
