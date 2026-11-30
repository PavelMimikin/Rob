namespace Models.Physics.Utils
{
	public class RaycastResult
	{
		public int HitCount;

		public RaycastHit[] Hits;

		public RaycastResult(int capacity = 8)
		{
		}
	}
}
