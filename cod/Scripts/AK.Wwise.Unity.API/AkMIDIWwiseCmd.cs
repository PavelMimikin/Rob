using System;

public class AkMIDIWwiseCmd : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public ushort uCmd
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public uint uArg
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	internal AkMIDIWwiseCmd(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkMIDIWwiseCmd obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkMIDIWwiseCmd()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkMIDIWwiseCmd()
	{
	}
}
