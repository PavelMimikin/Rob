using Game.Global.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerRotationInputModel : IRotationModel
	{
		private float _yaw;

		private float _pitch;

		private float _roll;

		public float Pitch
		{
			get
			{
				return 0f;
			}
		}

		public float Roll
		{
			get
			{
				return 0f;
			}
		}

		public float Yaw
		{
			get
			{
				return 0f;
			}
		}

		float IRotationModel.Yaw
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		float IRotationModel.Pitch
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		float IRotationModel.Roll
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Quaternion Rotation { get; private set; }

		public Vector2 Look { get; set; }

		public void SetRotation(float yaw, float pitch, float roll = 0f)
		{
		}

		public void SetRotation(Quaternion rotation)
		{
		}
	}
}
