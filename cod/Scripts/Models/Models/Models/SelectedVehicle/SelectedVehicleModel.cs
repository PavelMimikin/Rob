using Framework.Replication.Data.Primitive;

namespace Models.Models.SelectedVehicle
{
	public class SelectedVehicleModel<TVehicle>
	{
		private readonly IPrimitiveData<TVehicle> _data;

		public TVehicle Vehicle
		{
			get
			{
				return default(TVehicle);
			}
			set
			{
			}
		}

		public SelectedVehicleModel(IPrimitiveData<TVehicle> data)
		{
		}
	}
}
