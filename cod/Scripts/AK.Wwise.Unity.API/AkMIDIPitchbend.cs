using System;

public class AkMIDIPitchbend : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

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

	internal AkMIDIPitchbend(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	internal static IntPtr getCPtr(AkMIDIPitchbend obj)
	{
		return (IntPtr)0;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	~AkMIDIPitchbend()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public AkMIDIPitchbend()
	{
	}
}
