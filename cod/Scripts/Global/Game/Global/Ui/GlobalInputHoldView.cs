using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.UI
{
	public class GlobalInputHoldView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _gameObject;

		[SerializeField]
		private Image _progress;

		private float _wasProgress;

		private void Awake()
		{
		}

		public void SetHoldProgress(float progress)
		{
		}
	}
}
