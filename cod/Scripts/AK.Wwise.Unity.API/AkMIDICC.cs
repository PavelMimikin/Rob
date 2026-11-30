using System;

public class AkMIDICC : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public byte byCc
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte byValue
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal AkMIDICC(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkMIDICC obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkMIDICC()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkMIDICC()
	{
	}
}
