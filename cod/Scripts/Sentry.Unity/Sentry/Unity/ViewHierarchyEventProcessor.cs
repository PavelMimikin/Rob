using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	public class ViewHierarchyEventProcessor : ISentryEventProcessorWithHint, ISentryEventProcessor
	{
		private readonly SentryUnityOptions _options;

		public ViewHierarchyEventProcessor(SentryUnityOptions sentryOptions)
		{
		}

		public SentryEvent Process(SentryEvent @event)
		{
			return null;
		}

		public SentryEvent Process(SentryEvent @event, SentryHint hint)
		{
			return null;
		}

		internal byte[] SerializeViewHierarchy(ViewHierarchy viewHierarchy)
		{
			return null;
		}

		internal ViewHierarchy CreateViewHierarchy(int maxRootGameObjectCount, int maxChildCount, int maxDepth)
		{
			return null;
		}

		internal void CreateNode(int remainingDepth, int maxChildCount, ViewHierarchyNode parentNode, Transform transform)
		{
		}
	}
}
