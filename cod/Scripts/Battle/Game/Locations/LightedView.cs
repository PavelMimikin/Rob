using UnityEngine;

namespace Game.Locations
{
	public class LightedView : MonoBehaviour
	{
		[SerializeField]
		private Renderer[] _rendererList;

		private bool _instantiated;

		private bool? _value;

		public void SetLight(bool isLight)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
