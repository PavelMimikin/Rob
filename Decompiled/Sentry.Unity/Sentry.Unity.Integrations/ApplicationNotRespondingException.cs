using System;

namespace Sentry.Unity.Integrations;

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
