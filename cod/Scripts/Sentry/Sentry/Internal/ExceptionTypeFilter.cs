using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	internal class ExceptionTypeFilter<TException> : IExceptionFilter where TException : Exception
	{
		[Nullable(1)]
		private readonly Type _filteredType;

		[NullableContext(1)]
		public bool Filter(Exception ex)
		{
			return false;
		}
	}
}
