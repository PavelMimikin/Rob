using UnityEngine;

namespace Game.Battle.SimpleDotPhysics.Models
{
	public class SleepStateSimpleDotPhysicsModel
	{
		public Vector3 LastPosition { get; set; }

		public bool IsSleeping { get; set; }

		public bool IsSleepingStateChanged { get; set; }
	}
}
