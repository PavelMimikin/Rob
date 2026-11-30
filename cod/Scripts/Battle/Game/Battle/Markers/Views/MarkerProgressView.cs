using UnityEngine;

namespace Game.Battle.Markers.Views
{
	public abstract class MarkerProgressView : MonoBehaviour
	{
		public abstract void SetProgress(float value);

		public abstract void SetColor(Color value);
	}
}
