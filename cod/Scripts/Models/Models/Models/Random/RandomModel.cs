using Framework.Replication.Data.Primitive;

namespace Models.Models.Random
{
	public class RandomModel
	{
		private readonly IPrimitiveData<long> _seed;

		public RandomModel(IPrimitiveData<long> seed)
		{
		}

		public long GetNextLong()
		{
			return 0L;
		}

		public int GetNextInt()
		{
			return 0;
		}

		public float GetNextFloat()
		{
			return 0f;
		}

		public bool CheckProbability(float probability)
		{
			return false;
		}
	}
}
