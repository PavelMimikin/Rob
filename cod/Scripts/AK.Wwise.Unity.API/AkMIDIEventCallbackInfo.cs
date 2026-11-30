using System;

public class AkMIDIEventCallbackInfo : AkEventCallbackInfo
{
	private IntPtr swigCPtr;

	public byte byChan
	{
		get
		{
			return 0;
		}
	}

	public byte byParam1
	{
		get
		{
			return 0;
		}
	}

	public byte byParam2
	{
		get
		{
			return 0;
		}
	}

	public AkMIDIEventTypes byType
	{
		get
		{
			return (AkMIDIEventTypes)0;
		}
	}

	public byte byOnOffNote
	{
		get
		{
			return 0;
		}
	}

	public byte byVelocity
	{
		get
		{
			return 0;
		}
	}

	public AkMIDICcTypes byCc
	{
		get
		{
			return AkMIDICcTypes.BANK_SELECT_COARSE;
		}
	}

	public byte byCcValue
	{
		get
		{
			return 0;
		}
	}

	public byte byValueLsb
	{
		get
		{
			return 0;
		}
	}

	public byte byValueMsb
	{
		get
		{
			return 0;
		}
	}

	public byte byAftertouchNote
	{
		get
		{
			return 0;
		}
	}

	public byte byNoteAftertouchValue
	{
		get
		{
			return 0;
		}
	}

	public byte byChanAftertouchValue
	{
		get
		{
			return 0;
		}
	}

	public byte byProgramNum
	{
		get
		{
			return 0;
		}
	}

	internal AkMIDIEventCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
		: base((IntPtr)0, false)
	{
	}

	internal static IntPtr getCPtr(AkMIDIEventCallbackInfo obj)
	{
		return (IntPtr)0;
	}

	internal override void setCPtr(IntPtr cPtr)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public AkMIDIEventCallbackInfo()
		: base((IntPtr)0, false)
	{
	}
}
