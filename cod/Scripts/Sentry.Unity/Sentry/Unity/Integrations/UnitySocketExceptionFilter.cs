using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Unity.Integrations
{
	internal class UnitySocketExceptionFilter : IExceptionFilter
	{
		[Nullable(1)]
		internal const string Message = "The requested address is not valid in this context";

		[NullableContext(1)]
		public bool Filter(Exception ex)
		{
			return false;
		}
	}
}
