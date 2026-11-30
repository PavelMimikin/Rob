using UnityEngine;

namespace Game.Battle.Ui.HUD.Compass
{
	public abstract class CompassMarkerModel
	{
		public float NormalizedPosition { get; set; }

		public Vector3 WorldPosition { get; protected set; }

		public float SqrDistance { get; set; }
	}
}
