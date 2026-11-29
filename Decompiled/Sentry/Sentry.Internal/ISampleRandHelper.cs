namespace Sentry.Internal;

internal interface ISampleRandHelper
{
	double GenerateSampleRand(string traceId);
}
