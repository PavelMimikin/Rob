using System;

public class AkMIDIPost : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public AkMIDIEvent midiEvent
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ulong uOffset
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	internal AkMIDIPost(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkMIDIPost obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkMIDIPost()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public void Clone(AkMIDIPost other)
	{
	}

	public static int GetSizeOf()
	{
		return 0;
	}

	public AkMIDIPost()
	{
	}
}
