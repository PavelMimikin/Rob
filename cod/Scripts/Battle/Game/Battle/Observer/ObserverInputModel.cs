using UnityEngine;

namespace Game.Battle.Observer
{
	public class ObserverInputModel
	{
		public float MoveSpeed { get; set; }

		public float MoveAcceleration { get; set; }

		public float RotateSpeed { get; set; }

		public float RotateAcceleration { get; set; }

		public float Fov { get; set; }

		public float FovAcceleration { get; set; }

		public Vector3 MoveDirection { get; set; }

		public Vector3 WorldPosition { get; set; }

		public Vector3 Orientation { get; set; }

		public bool MoveXZOnly { get; set; }
	}
}
