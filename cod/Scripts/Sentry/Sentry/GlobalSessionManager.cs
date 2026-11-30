using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Infrastructure;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class GlobalSessionManager : ISessionManager
	{
		[Nullable(1)]
		private const string PersistedSessionFileName = ".session";

		[Nullable(1)]
		private readonly ISystemClock _clock;

		[Nullable(1)]
		private readonly Func<string, PersistedSessionUpdate> _persistedSessionProvider;

		[Nullable(1)]
		private readonly SentryOptions _options;

		private readonly string _persistenceDirectoryPath;

		private SentrySession _currentSession;

		private DateTimeOffset? _lastPauseTimestamp;

		internal SentrySession CurrentSession
		{
			get
			{
				return null;
			}
		}

		public bool IsSessionActive
		{
			get
			{
				return false;
			}
		}

		[NullableContext(1)]
		public GlobalSessionManager(SentryOptions options, [Nullable(2)] ISystemClock clock = null, [Nullable(new byte[] { 2, 1, 1 })] Func<string, PersistedSessionUpdate> persistedSessionProvider = null)
		{
		}

		[NullableContext(1)]
		private void PersistSession(SessionUpdate update, DateTimeOffset? pauseTimestamp = null, bool pendingUnhandled = false)
		{
		}

		private void DeletePersistedSession()
		{
		}

		public SessionUpdate TryRecoverPersistedSession()
		{
			return null;
		}

		public SessionUpdate StartSession()
		{
			return null;
		}

		[NullableContext(1)]
		private SessionUpdate EndSession(SentrySession session, DateTimeOffset timestamp, SessionEndStatus status)
		{
			return null;
		}

		public SessionUpdate EndSession(DateTimeOffset timestamp, SessionEndStatus status)
		{
			return null;
		}

		public SessionUpdate EndSession(SessionEndStatus status)
		{
			return null;
		}

		public void PauseSession()
		{
		}

		[NullableContext(1)]
		public IReadOnlyList<SessionUpdate> ResumeSession()
		{
			return null;
		}

		public SessionUpdate ReportError()
		{
			return null;
		}

		public void MarkSessionAsUnhandled()
		{
		}
	}
}
