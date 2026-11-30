using Framework.Replication.Data.Primitive;

namespace Models.Models.CarSiren
{
	public class CarSirenModel
	{
		private readonly IPrimitiveData<bool> _isEnabled;

		public bool IsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public long DisableTs { get; set; }

		public CarSirenModel(IPrimitiveData<bool> isEnabled)
		{
		}
	}
}
