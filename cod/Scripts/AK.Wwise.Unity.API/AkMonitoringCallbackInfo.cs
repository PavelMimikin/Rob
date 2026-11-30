using System;

public class AkMonitoringCallbackInfo : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public AkMonitorErrorCode errorCode
	{
		get
		{
			return AkMonitorErrorCode.ErrorCode_NoError;
		}
	}

	public AkMonitorErrorLevel errorLevel
	{
		get
		{
			return (AkMonitorErrorLevel)0;
		}
	}

	public uint playingID
	{
		get
		{
			return 0u;
		}
	}

	public ulong gameObjID
	{
		get
		{
			return 0uL;
		}
	}

	public string message
	{
		get
		{
			return null;
		}
	}

	internal AkMonitoringCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkMonitoringCallbackInfo obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkMonitoringCallbackInfo()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkMonitoringCallbackInfo()
	{
	}
}
