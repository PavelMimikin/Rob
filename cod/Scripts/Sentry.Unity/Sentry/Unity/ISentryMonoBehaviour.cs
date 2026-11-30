using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(2)]
	internal interface ISentryMonoBehaviour
	{
		event Action ApplicationResuming;

		[NullableContext(1)]
		Coroutine StartCoroutine(IEnumerator routine);

		[NullableContext(1)]
		void QueueCoroutine(IEnumerator routine);
	}
}
