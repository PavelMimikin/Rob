using Framework.Replication.Data.Primitive;

namespace Models.Models.VehicleMapTransform
{
	public class VehicleMapTransformModel
	{
		private readonly IPrimitiveData<int> _x;

		private readonly IPrimitiveData<int> _z;

		public int X
		{
			get
			{
				return 0;
			}
		}

		public int Z
		{
			get
			{
				return 0;
			}
		}

		public VehicleMapTransformModel(IPrimitiveData<int> x, IPrimitiveData<int> z)
		{
		}

		public void Set(int x, int z)
		{
		}

		private void UpdateData(IPrimitiveData<int> data, int value)
		{
		}
	}
}
