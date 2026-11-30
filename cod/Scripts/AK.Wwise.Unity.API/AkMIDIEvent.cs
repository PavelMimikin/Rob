using System;

public class AkMIDIEvent : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public byte byChan
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public AkMIDIGen Gen
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AkMIDICC Cc
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AkMIDINote NoteOnOff
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AkMIDIPitchbend PitchBend
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AkMIDINoteAftertouch NoteAftertouch
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AkMIDIChannelAftertouch ChanAftertouch
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AkMIDIProgramChange ProgramChange
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AkMIDIWwiseCmd WwiseCmd
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AkMIDIEventTypes byType
	{
		get
		{
			return (AkMIDIEventTypes)0;
		}
		set
		{
		}
	}

	public byte byOnOffNote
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

	public AkMIDICcTypes byCc
	{
		get
		{
			return AkMIDICcTypes.BANK_SELECT_COARSE;
		}
		set
		{
		}
	}

	public byte byCcValue
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte byValueLsb
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte byValueMsb
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte byAftertouchNote
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte byNoteAftertouchValue
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte byChanAftertouchValue
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte byProgramNum
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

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

	internal AkMIDIEvent(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkMIDIEvent obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkMIDIEvent()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkMIDIEvent()
	{
	}
}
