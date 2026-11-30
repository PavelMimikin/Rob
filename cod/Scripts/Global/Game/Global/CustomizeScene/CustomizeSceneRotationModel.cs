namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneRotationModel
	{
		private float _rotationVelocity;

		private float _smoothTime;

		public float ToRotation { get; private set; }

		public float Rotation { get; private set; }

		public bool IsAutoReturning { get; private set; }

		public float AutoReturnStartRotation { get; private set; }

		public float AutoReturnElapsedTime { get; private set; }

		public bool NeedReset { get; set; }

		public bool NeedFastReset { get; set; }

		public void SetInputRotation(float targetRotation, float smoothTime)
		{
		}

		public void StartAutoReturn(float targetAngle)
		{
		}

		public void SetAutoReturnRotation(float rotation, float elapsedTime)
		{
		}

		public void ForceRotate(float toRotation)
		{
		}

		public void CalculateRotation(float deltaTime)
		{
		}

		public void ConstrainRotation(float rotationMinLimit, float rotationMaxLimit)
		{
		}
	}
}
