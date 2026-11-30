using AK.Wwise.Unity.WwiseAddressables;

public class AkSoundEngineController
{
	private static AkSoundEngineController ms_Instance;

	public static AkSoundEngineController Instance
	{
		get
		{
			return null;
		}
	}

	private AkSoundEngineController()
	{
	}

	~AkSoundEngineController()
	{
	}

	public void LateUpdate()
	{
	}

	private AkWwiseAddressablesInitializationSettings GetInitSettingsInstance()
	{
		return null;
	}

	public void Init(AkInitializer akInitializer)
	{
	}

	public void OnDisable()
	{
	}

	public void Terminate()
	{
	}

	public void OnApplicationPause(bool pauseStatus)
	{
	}

	public void OnApplicationFocus(bool focus)
	{
	}

	private void ActivateAudio(bool activate, bool renderAnyway = false)
	{
	}
}
