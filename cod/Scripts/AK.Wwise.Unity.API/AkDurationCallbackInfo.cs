using System;

public class AkDurationCallbackInfo : AkEventCallbackInfo
{
	private IntPtr swigCPtr;

	public float fDuration
	{
		get
		{
			return 0f;
		}
	}

	public float fEstimatedDuration
	{
		get
		{
			return 0f;
		}
	}

	public uint audioNodeID
	{
		get
		{
			return 0u;
		}
	}

	public uint mediaID
	{
		get
		{
			return 0u;
		}
	}

	public bool bStreaming
	{
		get
		{
			return false;
		}
	}

	internal AkDurationCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
		: base((IntPtr)0, false)
	{
	}

	internal static IntPtr getCPtr(AkDurationCallbackInfo obj)
	{
		return (IntPtr)0;
	}

	internal override void setCPtr(IntPtr cPtr)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public AkDurationCallbackInfo()
		: base((IntPtr)0, false)
	{
	}
}
