using System;

public class AkOutputDeviceInfo : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public uint pluginID
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public uint audioDeviceShareset
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public uint idDevice
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public AkChannelConfig channelConfig
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Ak3DAudioSinkCapabilities capabilities
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IntPtr customData
	{
		get
		{
			return (IntPtr)0;
		}
		set
		{
		}
	}

	internal AkOutputDeviceInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkOutputDeviceInfo obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkOutputDeviceInfo()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkOutputDeviceInfo()
	{
	}
}
