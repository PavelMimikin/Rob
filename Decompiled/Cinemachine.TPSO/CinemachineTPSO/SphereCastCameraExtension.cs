using UnityEngine;

namespace CinemachineTPSO;

internal static class SphereCastCameraExtension
{
	public class SphereCastResult
	{
		public int HitCount;

		public RaycastHit[] Hits;

		public bool[] HitOverlaps;

		public SphereCastResult(int capacity = 8)
		{
		}

		public void UpdateCapacity(int newCapacity)
		{
		}
	}

	private static RaycastHit[] _sphereCastResults;

	public static void CameraLineSphereCast(in Vector3 from, in Vector3 direction, float length, float radius, int layerMask, in string ignoreTag, SphereCastResult result)
	{
	}
}
