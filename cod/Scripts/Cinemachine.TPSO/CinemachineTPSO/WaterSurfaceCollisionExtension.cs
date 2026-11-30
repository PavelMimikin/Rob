using Cinemachine;
using UnityEngine;

namespace CinemachineTPSO
{
	public class WaterSurfaceCollisionExtension : CinemachineExtension
	{
		private readonly Collider[] _overlapResults;

		protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
		{
		}
	}
}
