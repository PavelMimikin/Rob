using System;
using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	public interface IExceptionFilter
	{
		bool Filter(Exception ex);
	}
}
