using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal interface IUpdatable<in T> : IUpdatable where T : IUpdatable<T>
	{
		[NullableContext(1)]
		void UpdateFrom(T source);
	}
	[NullableContext(1)]
	internal interface IUpdatable
	{
		void UpdateFrom(object source);
	}
}
