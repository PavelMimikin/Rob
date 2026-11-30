using System;

public class AkBankCallbackInfo : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public uint bankID
	{
		get
		{
			return 0u;
		}
	}

	public IntPtr inMemoryBankPtr
	{
		get
		{
			return (IntPtr)0;
		}
	}

	public AKRESULT loadResult
	{
		get
		{
			return AKRESULT.AK_NotImplemented;
		}
	}

	internal AkBankCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkBankCallbackInfo obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkBankCallbackInfo()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkBankCallbackInfo()
	{
	}
}
