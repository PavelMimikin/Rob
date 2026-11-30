using UnityEngine;

namespace Game.Locations.Coastline
{
	public class CoastlineView : MonoBehaviour
	{
		[SerializeField]
		private Vector3[] _spline;

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		public void UpdateEmitterPosition(Vector3 targetPosition)
		{
		}

		public void SetData(GameObject soundEmitter, Vector3[] points)
		{
		}

		private static Vector3 GetNearestPoint(Vector3[] coastline, Vector3 c)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private static Vector3 GetNearestPoint(Vector3 a, Vector3 b, Vector3 c)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
