using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface ICloneable<out T>
	{
		T Clone();
	}
}
