using AK.Wwise;
using UnityEngine;

namespace Game.Global.Sounds
{
	public class SoundPlayer : MonoBehaviour
	{
		[SerializeField]
		private GameObject _soundEmitter;

		[SerializeField]
		private Event _startEvent;

		[SerializeField]
		private Event _endEvent;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
