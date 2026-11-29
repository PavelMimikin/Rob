namespace Sentry;

public enum SpanStatus
{
	Ok,
	DeadlineExceeded,
	Unauthenticated,
	PermissionDenied,
	NotFound,
	ResourceExhausted,
	InvalidArgument,
	Unimplemented,
	Unavailable,
	InternalError,
	UnknownError,
	Cancelled,
	AlreadyExists,
	FailedPrecondition,
	Aborted,
	OutOfRange,
	DataLoss
}
