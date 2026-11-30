using System.Numerics;

namespace Models.Models.ShotInterpolation
{
	public class ShotInterpolationModel
	{
		private Vector3 _transform;

		private Vector3 _lookDirection;

		private Vector3 _oldTransform;

		public Vector3 Position
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 LookDirection
		{
			get
			{
				return default(Vector3);
			}
		}

		public long ShotLookOffset { get; set; }

		public long ShotPositionOffset { get; set; }

		public void SetPosition(float x, float y, float z)
		{
		}

		public void SetLookDirection(float lookDirectionX, float lookDirectionY, float lookDirectionZ)
		{
		}

		public void Interpolate(long period, float lookDirectionX, float lookDirectionY, float lookDirectionZ, out Vector3 lerpTransform, out Vector3 lerpLookDirection)
		{
			lerpTransform = default(Vector3);
			lerpLookDirection = default(Vector3);
		}

		private void Lerp(float x, float y, float z, float delta, Vector3 oldValue, out Vector3 result)
		{
			result = default(Vector3);
		}
	}
}
