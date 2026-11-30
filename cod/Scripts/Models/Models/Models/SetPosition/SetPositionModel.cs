using Framework.Replication.Data.Primitive;
using Models.Models.PositionModel;

namespace Models.Models.SetPosition
{
	public class SetPositionModel : IPositionModel
	{
		private const float _eps = 1E-08f;

		private readonly IPrimitiveData<float> _x;

		private readonly IPrimitiveData<float> _y;

		private readonly IPrimitiveData<float> _z;

		public float X
		{
			get
			{
				return 0f;
			}
		}

		public float Y
		{
			get
			{
				return 0f;
			}
		}

		public float Z
		{
			get
			{
				return 0f;
			}
		}

		public SetPositionModel(IPrimitiveData<float> x, IPrimitiveData<float> y, IPrimitiveData<float> z)
		{
		}

		public void Set(float x, float y, float z)
		{
		}
	}
}
