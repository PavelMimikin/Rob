using System;

public class AkMusicSyncCallbackInfo : AkCallbackInfo
{
	private IntPtr swigCPtr;

	public uint playingID
	{
		get
		{
			return 0u;
		}
	}

	public int segmentInfo_iCurrentPosition
	{
		get
		{
			return 0;
		}
	}

	public int segmentInfo_iPreEntryDuration
	{
		get
		{
			return 0;
		}
	}

	public int segmentInfo_iActiveDuration
	{
		get
		{
			return 0;
		}
	}

	public int segmentInfo_iPostExitDuration
	{
		get
		{
			return 0;
		}
	}

	public int segmentInfo_iRemainingLookAheadTime
	{
		get
		{
			return 0;
		}
	}

	public float segmentInfo_fBeatDuration
	{
		get
		{
			return 0f;
		}
	}

	public float segmentInfo_fBarDuration
	{
		get
		{
			return 0f;
		}
	}

	public float segmentInfo_fGridDuration
	{
		get
		{
			return 0f;
		}
	}

	public float segmentInfo_fGridOffset
	{
		get
		{
			return 0f;
		}
	}

	public AkCallbackType musicSyncType
	{
		get
		{
			return (AkCallbackType)0;
		}
	}

	public string userCueName
	{
		get
		{
			return null;
		}
	}

	internal AkMusicSyncCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
		: base((IntPtr)0, false)
	{
	}

	internal static IntPtr getCPtr(AkMusicSyncCallbackInfo obj)
	{
		return (IntPtr)0;
	}

	internal override void setCPtr(IntPtr cPtr)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public AkMusicSyncCallbackInfo()
		: base((IntPtr)0, false)
	{
	}
}
