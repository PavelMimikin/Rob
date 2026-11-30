using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Data.Primitive;
using Models.Models.PositionModel;
using Models.Models.RotationModel;

namespace Models.Models.TransformModel
{
	public class TransformModel : ITransformModel, IPositionModel, IRotationModel
	{
		private const float _eps = 1E-08f;

		private readonly IPrimitiveData<float> _x;

		private readonly IPrimitiveData<float> _y;

		private readonly IPrimitiveData<float> _z;

		private readonly IPrimitiveData<float> _rx;

		private readonly IPrimitiveData<float> _ry;

		private readonly IPrimitiveData<float> _rz;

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

		public float Rx
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Ry
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Rz
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Pitch
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Yaw
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Roll
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public TransformModel(IPrimitiveData<float> x, IPrimitiveData<float> y, IPrimitiveData<float> z, IPrimitiveData<float> rx, IPrimitiveData<float> ry, IPrimitiveData<float> rz)
		{
		}

		public void SetPosition(float x, float y, float z)
		{
		}

		public void SetPosition([In][IsReadOnly] ref Vector3 position)
		{
		}

		public override string ToString()
		{
			return null;
		}

		void ITransformModel.SetPosition([In][IsReadOnly] ref Vector3 position)
		{
		}
	}
}
