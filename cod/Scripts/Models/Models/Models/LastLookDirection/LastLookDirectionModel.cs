using System.Numerics;

namespace Models.Models.LastLookDirection
{
	public class LastLookDirectionModel
	{
		public float Yaw { get; private set; }

		public float Pitch { get; private set; }

		public Vector3 Direction { get; private set; }

		public void Set(float yaw, float pitch)
		{
		}
	}
}
