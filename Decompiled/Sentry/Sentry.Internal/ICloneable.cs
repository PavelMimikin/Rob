namespace Sentry.Internal;

internal interface ICloneable<out T> where T : notnull
{
	T Clone();
}
