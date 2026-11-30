using UnityEngine;

public class AkBasePlatformSettings : ScriptableObject
{
	public virtual AkInitializationSettings AkInitializationSettings
	{
		get
		{
			return null;
		}
	}

	public virtual AkSpatialAudioInitSettings AkSpatialAudioInitSettings
	{
		get
		{
			return null;
		}
	}

	public virtual AkCallbackManager.InitializationSettings CallbackManagerInitializationSettings
	{
		get
		{
			return null;
		}
	}

	public virtual string SoundBankPersistentDataPath
	{
		get
		{
			return null;
		}
	}

	public virtual string InitialLanguage
	{
		get
		{
			return null;
		}
	}

	public virtual bool LoadBanksAsynchronously
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual bool SuspendAudioDuringFocusLoss
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual bool RenderDuringFocusLoss
	{
		get
		{
			return false;
		}
	}

	public virtual string SoundbankPath
	{
		get
		{
			return null;
		}
	}

	public virtual AkCommunicationSettings AkCommunicationSettings
	{
		get
		{
			return null;
		}
	}

	public virtual bool UseSubFoldersForGeneratedFiles
	{
		get
		{
			return false;
		}
	}

	public virtual uint MemoryDebugLevel
	{
		get
		{
			return 0u;
		}
	}

	public virtual bool IsDecodedBankEnabled
	{
		get
		{
			return false;
		}
	}

	public virtual bool IsAutoBankEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual float defaultListenerScalingFactor
	{
		get
		{
			return 0f;
		}
	}
}
