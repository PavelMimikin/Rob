using System;
using System.Collections.Generic;

namespace Core.EventBus
{
	public class SoundEventBus
	{
		private class Subscription<T> : IDisposable
		{
			private readonly SoundEventBus _eventBus;

			private readonly Action<T> _handler;

			public Subscription(SoundEventBus eventBus, Action<T> handler)
			{
			}

			public void Dispose()
			{
			}
		}

		private readonly Dictionary<Type, List<Delegate>> _subscribers;

		private static SoundEventBus _instance;

		public static SoundEventBus Instance
		{
			get
			{
				return null;
			}
		}

		public void SendEvent<T>(T eventMessage)
		{
		}

		public IDisposable Subscribe<T>(Action<T> handler)
		{
			return null;
		}

		private void Unsubscribe<T>(Action<T> handler)
		{
		}
	}
}
