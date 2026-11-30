using Framework.Replication.Data.Primitive;

namespace Models.Models.CapsuleColliderParamsModel
{
	public class ReplicatedCapsuleColliderParamsModel : ICapsuleColliderParamsModel
	{
		private readonly IPrimitiveData<float> _radius;

		private readonly IPrimitiveData<float> _length;

		private readonly IPrimitiveData<float> _distanceToGround;

		public float Radius
		{
			get
			{
				return 0f;
			}
		}

		public float Length
		{
			get
			{
				return 0f;
			}
		}

		public float DistanceToGround
		{
			get
			{
				return 0f;
			}
		}

		public ReplicatedCapsuleColliderParamsModel(IPrimitiveData<float> radius, IPrimitiveData<float> length, IPrimitiveData<float> distanceToGround)
		{
		}

		public void SetParams(float radius, float length, float distanceToGround)
		{
		}
	}
}
