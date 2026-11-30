using Framework.Replication.Data.Primitive;

namespace Models.Models.Aiming
{
	public class AimingModel
	{
		private readonly IPrimitiveData<bool> _aiming;

		public bool IsAimed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public AimingModel(IPrimitiveData<bool> aiming)
		{
		}
	}
}
