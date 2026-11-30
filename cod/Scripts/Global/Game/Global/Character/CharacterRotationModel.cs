using UnityEngine;

namespace Game.Global.Character
{
	public class CharacterRotationModel : IRotationModel
	{
		public Quaternion LookRotation { get; set; }

		public float LookYaw { get; set; }

		public float Yaw { get; set; }

		public float Pitch { get; set; }

		public float Roll { get; set; }
	}
}
