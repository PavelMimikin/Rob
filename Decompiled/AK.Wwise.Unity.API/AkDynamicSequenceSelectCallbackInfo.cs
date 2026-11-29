using System;

public class AkDynamicSequenceSelectCallbackInfo : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public uint audioNodeID
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public int msDelay
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public IntPtr pCustomInfo
	{
		get
		{
			return (IntPtr)0;
		}
		set
		{
		}
	}

	public IntPtr arExternalSources
	{
		get
		{
			return (IntPtr)0;
		}
		set
		{
		}
	}

	internal AkDynamicSequenceSelectCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkDynamicSequenceSelectCallbackInfo obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkDynamicSequenceSelectCallbackInfo()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkDynamicSequenceSelectCallbackInfo()
	{
	}
}
