using System.Collections;
using UnityEngine;

namespace Core
{
	public interface IScheduler
	{
		Coroutine StartCoroutine(IEnumerator enumerator);

		void StopCoroutine(Coroutine coroutine);
	}
}
