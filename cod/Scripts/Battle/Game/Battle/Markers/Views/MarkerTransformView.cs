using UnityEngine;

namespace Game.Battle.Markers.Views
{
	public abstract class MarkerTransformView : MonoBehaviour
	{
		public abstract void SetPosition(Vector3 value);

		public abstract void SetRotation(Quaternion value);

		public abstract void SetPositionAndRotation(Vector3 position, Quaternion rotation);

		public abstract void SetLocalScale(float value);
	}
}
