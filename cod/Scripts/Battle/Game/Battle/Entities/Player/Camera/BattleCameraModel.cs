using UnityEngine;

namespace Game.Battle.Entities.Player.Camera
{
	public class BattleCameraModel
	{
		private static readonly Quaternion _flip;

		public Vector3 Position { get; private set; }

		public Quaternion Orientation { get; private set; }

		public Quaternion LookAtCameraOrientation { get; private set; }

		public Vector3 Forward { get; set; }

		public Vector3 Right { get; set; }

		public Vector3 Up { get; set; }

		public float DistanceToFollowTarget { get; set; }

		public void SetPositionAndRotation(Vector3 position, Quaternion orientation)
		{
		}
	}
}
