namespace Models.Physics.SphereCast.Data
{
	public class SphereCastResult
	{
		public int HitCount;

		public SphereCastHit[] Hits;

		public SphereCastResult(int capacity = 8)
		{
		}
	}
}
