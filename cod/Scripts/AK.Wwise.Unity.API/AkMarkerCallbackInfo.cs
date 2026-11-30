using System;

public class AkMarkerCallbackInfo : AkEventCallbackInfo
{
	private IntPtr swigCPtr;

	public uint uIdentifier
	{
		get
		{
			return 0u;
		}
	}

	public uint uPosition
	{
		get
		{
			return 0u;
		}
	}

	public string strLabel
	{
		get
		{
			return null;
		}
	}

	internal AkMarkerCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
		: base((IntPtr)0, false)
	{
	}

	internal static IntPtr getCPtr(AkMarkerCallbackInfo obj)
	{
		return (IntPtr)0;
	}

	internal override void setCPtr(IntPtr cPtr)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public AkMarkerCallbackInfo()
		: base((IntPtr)0, false)
	{
	}
}
