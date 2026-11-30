namespace Models.Models.BattleCharacterHelicopterInput
{
	public class BattleCharacterHelicopterInputModel
	{
		public bool ContainsThrustInput { get; private set; }

		public float Thrust { get; private set; }

		public bool ContainsRotationInput { get; private set; }

		public float Rotation { get; private set; }

		public bool ContainsTiltInput { get; private set; }

		public float TiltX { get; private set; }

		public float TiltZ { get; private set; }

		public void SetThrustInput(float thrust)
		{
		}

		public void SetRotationInput(float rotation)
		{
		}

		public void SetTiltInput(float tiltX, float tiltZ)
		{
		}

		public void Clear()
		{
		}
	}
}
