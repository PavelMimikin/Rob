using Framework.Replication.Data.Primitive;
using Models.References.KinematicObject;

namespace Models.Models.KinematicObjectsControllerStateModel
{
	public class KinematicObjectsControllerStateModel : IKinematicObjectsControllerStateModel
	{
		private readonly IPrimitiveData<KinematicObjectMovementStateDescription> _state;

		private readonly IPrimitiveData<long> _stateChangeOverTs;

		public KinematicObjectMovementStateDescription Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long TransitionEndTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public KinematicObjectsControllerStateModel(IPrimitiveData<KinematicObjectMovementStateDescription> state, IPrimitiveData<long> stateChangeOverTs)
		{
		}
	}
}
