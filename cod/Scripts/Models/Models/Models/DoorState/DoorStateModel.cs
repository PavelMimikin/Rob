using Framework.Replication.Data.Primitive;
using Models.References.Door;

namespace Models.Models.DoorState
{
	public class DoorStateModel
	{
		private readonly IPrimitiveData<DoorStateDescription> _state;

		public DoorStateDescription Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public DoorStateModel(IPrimitiveData<DoorStateDescription> state)
		{
		}

		public bool IsOpened()
		{
			return false;
		}

		public bool IsClosed()
		{
			return false;
		}
	}
}
