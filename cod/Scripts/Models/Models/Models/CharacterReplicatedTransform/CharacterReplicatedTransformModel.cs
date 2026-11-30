using System.Numerics;
using Framework.Replication.Data.Primitive;

namespace Models.Models.CharacterReplicatedTransform
{
	public class CharacterReplicatedTransformModel
	{
		private const float _eps = 1E-08f;

		private readonly IPrimitiveData<Vector3> _position;

		private readonly IPrimitiveData<float> _rx;

		private readonly IPrimitiveData<float> _ry;

		private readonly IPrimitiveData<float> _rz;

		public Vector3 Position
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public float Rx
		{
			get
			{
				return 0f;
			}
		}

		public float Ry
		{
			get
			{
				return 0f;
			}
		}

		public float Rz
		{
			get
			{
				return 0f;
			}
		}

		public CharacterReplicatedTransformModel(IPrimitiveData<Vector3> position, IPrimitiveData<float> rx, IPrimitiveData<float> ry, IPrimitiveData<float> rz)
		{
		}

		public void SetRotation(float rx, float ry, float rz)
		{
		}
	}
}
