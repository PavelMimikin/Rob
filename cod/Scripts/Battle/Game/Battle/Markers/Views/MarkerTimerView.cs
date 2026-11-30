using UnityEngine;

namespace Game.Battle.Markers.Views
{
	public abstract class MarkerTimerView : MonoBehaviour
	{
		public abstract void SetTime(long timeMs);

		public abstract void SetColor(Color value);
	}
}
