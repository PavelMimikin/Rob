using System;
using UnityEngine;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityView : MonoBehaviour
	{
		private readonly int _startTrigger;

		private readonly int _resetTrigger;

		private readonly int _progress;

		private readonly int _hasAccess;

		[SerializeField]
		private Animator _animator;

		public Action<string> SoundEventPosted;

		public Action<string> SoundEventStopped;

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		public void PlayStart()
		{
		}

		public void PlayReset()
		{
		}

		public void SetProgress(float value)
		{
		}

		public void SetHasAccess(bool value)
		{
		}

		public void ResetToIdle()
		{
		}

		public void PostEvent(string key)
		{
		}

		public void StopEvent(string key)
		{
		}
	}
}
