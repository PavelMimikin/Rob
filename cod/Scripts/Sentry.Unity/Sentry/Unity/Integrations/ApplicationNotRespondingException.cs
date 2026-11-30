using System;
using System.Runtime.CompilerServices;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	public class ApplicationNotRespondingException : Exception
	{
		internal ApplicationNotRespondingException()
		{
		}

		internal ApplicationNotRespondingException(string message)
		{
		}

		internal ApplicationNotRespondingException(string message, Exception innerException)
		{
		}
	}
}
