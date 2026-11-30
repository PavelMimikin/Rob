using System;

public class AkBehavioralPositioningData : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public float center
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float panLR
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float panBF
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float panDU
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float panSpatMix
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Ak3DSpatializationMode spatMode
	{
		get
		{
			return Ak3DSpatializationMode.AK_SpatializationMode_None;
		}
		set
		{
		}
	}

	public AkSpeakerPanningType panType
	{
		get
		{
			return AkSpeakerPanningType.AK_DirectSpeakerAssignment;
		}
		set
		{
		}
	}

	public bool enableHeightSpread
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal AkBehavioralPositioningData(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkBehavioralPositioningData obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkBehavioralPositioningData()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkBehavioralPositioningData()
	{
	}
}
