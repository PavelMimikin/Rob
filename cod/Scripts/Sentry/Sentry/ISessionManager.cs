using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(2)]
	internal interface ISessionManager
	{
		bool IsSessionActive { get; }

		SessionUpdate TryRecoverPersistedSession();

		SessionUpdate StartSession();

		SessionUpdate EndSession(DateTimeOffset timestamp, SessionEndStatus status);

		SessionUpdate EndSession(SessionEndStatus status);

		void PauseSession();

		[NullableContext(1)]
		IReadOnlyList<SessionUpdate> ResumeSession();

		SessionUpdate ReportError();

		void MarkSessionAsUnhandled();
	}
}
