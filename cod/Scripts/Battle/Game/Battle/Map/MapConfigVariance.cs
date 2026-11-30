using UnityEngine;

namespace Game.Battle.Map
{
	public class MapConfigVariance
	{
		public Vector2 Position { get; set; }

		public float Rotation { get; set; }

		public float CameraSize { get; set; }

		public RectTransform ResizeContainer { get; set; }
	}
}
