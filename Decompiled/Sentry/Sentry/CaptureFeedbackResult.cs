namespace Sentry;

public enum CaptureFeedbackResult
{
	Success,
	UnknownError,
	DisabledHub,
	EmptyMessage,
	DroppedByEventProcessor
}
