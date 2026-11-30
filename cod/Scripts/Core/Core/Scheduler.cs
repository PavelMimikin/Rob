using System.Collections;
using UnityEngine;

namespace Core
{
	public class Scheduler : IScheduler
	{
		private readonly MonoBehaviour _behaviour;

		public Scheduler(MonoBehaviour behaviour)
		{
		}

		public Coroutine StartCoroutine(IEnumerator enumerator)
		{
			return null;
		}

		public void StopCoroutine(Coroutine coroutine)
		{
		}
	}
}
