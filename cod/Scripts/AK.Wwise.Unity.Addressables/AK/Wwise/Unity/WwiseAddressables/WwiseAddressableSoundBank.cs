using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace AK.Wwise.Unity.WwiseAddressables
{
	[Serializable]
	public class WwiseAddressableSoundBank : ScriptableObject, ISerializationCallbackReceiver
	{
		public delegate void BankLoadHandler();

		[SerializeField]
		internal WwiseBankPerPlatformEntry[] m_dataPerPlatformList;

		[SerializeField]
		internal WwiseBankPerPlatformEntry currentPlatformAssets;

		[NonSerialized]
		internal BankLoadState loadState;

		[NonSerialized]
		internal string currentLanguage;

		[NonSerialized]
		internal uint soundbankId;

		[NonSerialized]
		internal GCHandle GCHandle;

		[NonSerialized]
		internal bool decodeBank;

		[NonSerialized]
		internal bool saveDecodedBank;

		[NonSerialized]
		internal HashSet<string> eventNames;

		[NonSerialized]
		internal int refCount;

		[NonSerialized]
		internal bool isAutoBank;

		[NonSerialized]
		internal uint bankType;

		public WwiseBankPerPlatformEntry CurrentPlatformAssets
		{
			get
			{
				return null;
			}
		}

		public uint SoundbankId
		{
			get
			{
				return 0u;
			}
		}

		public BankLoadState LoadState
		{
			get
			{
				return BankLoadState.Unloaded;
			}
		}

		public bool IsAutoBank
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public uint BankType
		{
			get
			{
				return 0u;
			}
			set
			{
			}
		}

		public string CurrentLanguage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Dictionary<string, AssetReferenceWwiseBankData> Data
		{
			get
			{
				return null;
			}
		}

		public Dictionary<string, StreamingMediaList> StreamingMedia
		{
			get
			{
				return null;
			}
		}

		public event BankLoadHandler OnBankLoaded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void BroadcastBankLoaded()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public void OnBeforeSerialize()
		{
		}
	}
}
