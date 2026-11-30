using Models.Physics.PhysicsBodies;

namespace Models.Utils.Data.Colliders
{
	public class CollidersIdData
	{
		public struct CollidersIdDataBodyEnumerator
		{
			private readonly CollidersIdData _data;

			private int _arrayIndex;

			private int _index;

			public PhysicsBodyId Current
			{
				get
				{
					return default(PhysicsBodyId);
				}
			}

			internal CollidersIdDataBodyEnumerator(CollidersIdData data)
			{
				_data = null;
				_arrayIndex = 0;
				_index = 0;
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

		public PhysicsBodyId this[int index]
		{
			get
			{
				return default(PhysicsBodyId);
			}
		}

		public CollidersIdDataBodyEnumerator GetEnumerator()
		{
			return default(CollidersIdDataBodyEnumerator);
		}
	}
}
