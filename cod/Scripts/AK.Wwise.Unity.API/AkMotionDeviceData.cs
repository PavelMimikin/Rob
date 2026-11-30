using System;

public class AkMotionDeviceData : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public AkMotionDeviceType deviceType
	{
		get
		{
			return AkMotionDeviceType.AkMotionDeviceType_Controller;
		}
		set
		{
		}
	}

	public AkMotionInputProfile inputProfile
	{
		get
		{
			return AkMotionInputProfile.AkMotionInputProfile_GenericRumble;
		}
		set
		{
		}
	}

	internal AkMotionDeviceData(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkMotionDeviceData obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkMotionDeviceData()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkMotionDeviceData()
	{
	}
}
