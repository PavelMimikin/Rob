namespace Models.Models.CapsuleColliderParamsModel
{
	public interface ICapsuleColliderParamsModel
	{
		float Radius { get; }

		float Length { get; }

		float DistanceToGround { get; }

		void SetParams(float radius, float length, float distanceToGround);
	}
}
