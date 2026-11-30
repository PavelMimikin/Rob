namespace Sentry
{
	public enum CaptureFeedbackResult
	{
		Success = 0,
		UnknownError = 1,
		DisabledHub = 2,
		EmptyMessage = 3,
		DroppedByEventProcessor = 4
	}
}
