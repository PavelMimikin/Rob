using AK.Wwise;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.TaxPoint
{
	public class TaxPointView : MonoBehaviour
	{
		[SerializeField]
		private Event _cashLockTimerSoundEvent;

		[SerializeField]
		private Event _cashLockTimerSoundStopEvent;

		[SerializeField]
		private GameObject _soundEmitter;

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public Transform TimerMarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		public void PostLoopSound()
		{
		}

		public void StopLoopSound()
		{
		}

		public void PostEndSound()
		{
		}
	}
}
