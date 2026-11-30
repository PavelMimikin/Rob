using UnityEngine;

namespace Game.Global.CustomizeScene
{
	public interface ICustomizeSceneRotationView
	{
		float InertiaTime { get; }

		float RotationSensitivity { get; }

		float SmoothTime { get; }

		float ResetRotationDuration { get; }

		AnimationCurve ResetRotationCurve { get; }
	}
}
