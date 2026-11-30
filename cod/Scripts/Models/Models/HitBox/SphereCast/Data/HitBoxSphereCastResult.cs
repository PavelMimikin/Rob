namespace Models.HitBox.SphereCast.Data
{
	public class HitBoxSphereCastResult
	{
		public int HitCount;

		public HitBoxSphereCastHit[] Hits;

		public HitBoxSphereCastResult(int capacity = 8)
		{
		}
	}
}
