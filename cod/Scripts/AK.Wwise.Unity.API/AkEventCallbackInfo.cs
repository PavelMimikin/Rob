using System;

public class AkEventCallbackInfo : AkCallbackInfo
{
	private IntPtr swigCPtr;

	public uint playingID
	{
		get
		{
			return 0u;
		}
	}

	public uint eventID
	{
		get
		{
			return 0u;
		}
	}

	internal AkEventCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
		: base((IntPtr)0, false)
	{
	}

	internal static IntPtr getCPtr(AkEventCallbackInfo obj)
	{
		return (IntPtr)0;
	}

	internal override void setCPtr(IntPtr cPtr)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public AkEventCallbackInfo()
		: base((IntPtr)0, false)
	{
	}
}
