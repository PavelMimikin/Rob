using Models.Physics.PhysicsBodies;

namespace Models.Utils.Data.Colliders;

public class CollidersIdData
{
	public struct CollidersIdDataBodyEnumerator
	{
		private readonly CollidersIdData _data = null;

		private int _arrayIndex = 0;

		private int _index = 0;

		public PhysicsBodyId Current => default;

		internal CollidersIdDataBodyEnumerator(CollidersIdData data)
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	public int BoxesCount;

	public PhysicsBodyId[] Boxes;

	public int TrianglesCount;

	public PhysicsBodyId[] Triangles;

	public int CapsulesCount;

	public PhysicsBodyId[] Capsules;

	public int HullsCount;

	public PhysicsBodyId[] Hulls;

	public int HullDataCount;

	public int[] HullData;

	public PhysicsBodyId this[int index] => default;

	public CollidersIdDataBodyEnumerator GetEnumerator()
	{
		return default;
	}
}
