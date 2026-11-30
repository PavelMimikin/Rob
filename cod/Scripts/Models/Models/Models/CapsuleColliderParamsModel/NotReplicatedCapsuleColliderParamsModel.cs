namespace Models.Models.CapsuleColliderParamsModel
{
	public class NotReplicatedCapsuleColliderParamsModel : ICapsuleColliderParamsModel
	{
		public float Radius { get; private set; }

		public float Length { get; private set; }

		public float DistanceToGround { get; private set; }

		public void SetParams(float radius, float length, float distanceToGround)
		{
		}
	}
}
