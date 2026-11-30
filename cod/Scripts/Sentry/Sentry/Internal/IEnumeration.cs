using System;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface IEnumeration : IComparable
	{
		internal string Value { get; }
	}
	internal interface IEnumeration<T> : IEquatable<T>, IComparable<T>, IEnumeration, IComparable
	{
	}
}
