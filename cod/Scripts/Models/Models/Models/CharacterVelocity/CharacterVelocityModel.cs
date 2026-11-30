using System.Numerics;

namespace Models.Models.CharacterVelocity
{
	public class CharacterVelocityModel
	{
		public float X { get; private set; }

		public float Y { get; private set; }

		public float Z { get; private set; }

		public Vector3 Value
		{
			get
			{
				return default(Vector3);
			}
		}

		public void Set(float x, float y, float z)
		{
		}
	}
}
