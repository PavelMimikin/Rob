using System;
using System.Collections;
using UnityEngine;

namespace Sentry.Unity;

internal interface ISentryMonoBehaviour
{
	event Action? ApplicationResuming;

	Coroutine StartCoroutine(IEnumerator routine);

	void QueueCoroutine(IEnumerator routine);
}
