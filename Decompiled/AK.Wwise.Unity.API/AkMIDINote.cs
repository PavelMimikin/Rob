using System;

public class AkMIDINote : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public byte byNote
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte byVelocity
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal AkMIDINote(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkMIDINote obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkMIDINote()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkMIDINote()
	{
	}
}
