using System;

public class AkUnitySoundEngineInitialization
{
	protected static AkUnitySoundEngineInitialization m_Instance;

	public Action initializationDelegate;

	public Action reInitializationDelegate;

	public Action terminationDelegate;

	public static AkUnitySoundEngineInitialization Instance
	{
		get
		{
			return null;
		}
	}

	public bool InitializeSoundEngine()
	{
		return false;
	}

	protected virtual void LoadInitBank()
	{
	}

	protected virtual void ClearBanks()
	{
	}

	protected virtual void ResetBanks()
	{
	}

	public bool ResetSoundEngine(bool isInPlayMode)
	{
		return false;
	}

	public bool ShouldKeepSoundEngineEnabled()
	{
		return false;
	}

	public void ResetSoundEngine()
	{
	}

	public void TerminateSoundEngine()
	{
	}

	private void TerminateSoundEngine(bool forceReset)
	{
	}
}
