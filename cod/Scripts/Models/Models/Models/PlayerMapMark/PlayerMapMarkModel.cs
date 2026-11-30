using Framework.Replication.Data.Primitive;

namespace Models.Models.PlayerMapMark
{
	public class PlayerMapMarkModel
	{
		private readonly IPrimitiveData<bool> _hasMark;

		private readonly IPrimitiveData<float> _x;

		private readonly IPrimitiveData<float> _y;

		private readonly IPrimitiveData<float> _z;

		public bool HasMark
		{
			get
			{
				return false;
			}
		}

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

		public PlayerMapMarkModel(IPrimitiveData<bool> hasMark, IPrimitiveData<float> x, IPrimitiveData<float> y, IPrimitiveData<float> z)
		{
		}

		public void Set(float x, float y, float z)
		{
		}

		public void Unset()
		{
		}

		private void Set(bool hasMark, float x, float y, float z)
		{
		}
	}
}
