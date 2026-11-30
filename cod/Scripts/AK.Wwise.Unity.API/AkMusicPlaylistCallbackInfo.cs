using System;

public class AkMusicPlaylistCallbackInfo : AkEventCallbackInfo
{
	private IntPtr swigCPtr;

	public uint playlistID
	{
		get
		{
			return 0u;
		}
	}

	public uint uNumPlaylistItems
	{
		get
		{
			return 0u;
		}
	}

	public uint uPlaylistSelection
	{
		get
		{
			return 0u;
		}
	}

	public uint uPlaylistItemDone
	{
		get
		{
			return 0u;
		}
	}

	internal AkMusicPlaylistCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
		: base((IntPtr)0, false)
	{
	}

	internal static IntPtr getCPtr(AkMusicPlaylistCallbackInfo obj)
	{
		return (IntPtr)0;
	}

	internal override void setCPtr(IntPtr cPtr)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public AkMusicPlaylistCallbackInfo()
		: base((IntPtr)0, false)
	{
	}
}
