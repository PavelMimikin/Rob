public abstract class AkCommonPlatformSettings : AkBasePlatformSettings
{
	public override AkInitializationSettings AkInitializationSettings
	{
		get
		{
			return null;
		}
	}

	public override AkSpatialAudioInitSettings AkSpatialAudioInitSettings
	{
		get
		{
			return null;
		}
	}

	public override AkCallbackManager.InitializationSettings CallbackManagerInitializationSettings
	{
		get
		{
			return null;
		}
	}

	public override string InitialLanguage
	{
		get
		{
			return null;
		}
	}

	public override bool IsDecodedBankEnabled
	{
		get
		{
			return false;
		}
	}

	public override bool IsAutoBankEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool LoadBanksAsynchronously
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override string SoundBankPersistentDataPath
	{
		get
		{
			return null;
		}
	}

	public override bool SuspendAudioDuringFocusLoss
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool RenderDuringFocusLoss
	{
		get
		{
			return false;
		}
	}

	public override string SoundbankPath
	{
		get
		{
			return null;
		}
	}

	public override bool UseSubFoldersForGeneratedFiles
	{
		get
		{
			return false;
		}
	}

	public override uint MemoryDebugLevel
	{
		get
		{
			return 0u;
		}
	}

	public override float defaultListenerScalingFactor
	{
		get
		{
			return 0f;
		}
	}

	public override AkCommunicationSettings AkCommunicationSettings
	{
		get
		{
			return null;
		}
	}

	protected abstract AkCommonUserSettings GetUserSettings();

	protected abstract AkCommonAdvancedSettings GetAdvancedSettings();

	protected abstract AkCommonCommSettings GetCommsSettings();
}
