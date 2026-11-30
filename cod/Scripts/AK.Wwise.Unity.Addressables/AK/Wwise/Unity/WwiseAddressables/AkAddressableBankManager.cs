using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace AK.Wwise.Unity.WwiseAddressables
{
	public class AkAddressableBankManager
	{
		public struct BankHandle : IEquatable<BankHandle>
		{
			public WwiseAddressableSoundBank Bank;

			public uint SoundBankId;

			public bool IgnoreRefCount;

			public bool RemoveFromBankDictionary;

			public int RefCount;

			public BankHandle(WwiseAddressableSoundBank bank, bool ignoreRefCount = false, bool removeFromBankDictionary = false)
			{
				Bank = null;
				SoundBankId = 0u;
				IgnoreRefCount = false;
				RemoveFromBankDictionary = false;
				RefCount = 0;
			}

			public void IncRef()
			{
			}

			public void DecRef(bool ignoreRefCount)
			{
			}

			public void UnloadBank()
			{
			}

			public bool Equals(BankHandle other)
			{
				return false;
			}

			public override bool Equals(object obj)
			{
				return false;
			}

			public override int GetHashCode()
			{
				return 0;
			}
		}

		private struct EventContainer
		{
			public string eventName;

			public object eventObject;

			public string methodName;

			public object[] methodArgs;

			public Type[] methodArgTypes;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadBank_003Ed__32 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public WwiseAddressableSoundBank bank;

			public bool decodeBank;

			public bool saveDecodedBank;

			public bool addToBankDictionary;

			public AkAddressableBankManager _003C_003E4__this;

			public bool loadAsync;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadBankAsync_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AssetReferenceWwiseBankData bankData;

			public bool loadAsync;

			public WwiseAddressableSoundBank bank;

			public AkAddressableBankManager _003C_003E4__this;

			private AsyncOperationHandle _003CasyncHandle_003E5__2;

			private TaskAwaiter<object> _003C_003Eu__1;

			private AsyncOperationHandle<IList<WwiseStreamingMediaAsset>> _003CstreamingAssetAsyncHandle_003E5__3;

			private TaskAwaiter<IList<WwiseStreamingMediaAsset>> _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static ConcurrentDictionary<string, WwiseAddressableSoundBank> m_AddressableBanks;

		public static ConcurrentDictionary<string, string> m_BanksToUnload;

		private static ConcurrentDictionary<uint, EventContainer> m_EventsToFireOnBankLoad;

		private static ConcurrentDictionary<string, BankHandle> m_BankHandles;

		private static readonly List<BankHandle> m_BanksToUnloadHandle;

		public const uint INVALID_SOUND_BANK_ID = 0u;

		private static WwiseAddressableSoundBank initBank;

		private static AkAddressableBankManager instance;

		private uint? m_wwiseMajorVersion;

		private Type m_AkEventType;

		public static ConcurrentDictionary<string, BankHandle> BankHandles
		{
			get
			{
				return null;
			}
		}

		public static WwiseAddressableSoundBank InitBank
		{
			get
			{
				return null;
			}
		}

		public static AkAddressableBankManager Instance
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public uint WwiseMajorVersion
		{
			get
			{
				return 0u;
			}
		}

		public string WriteableMediaDirectory
		{
			get
			{
				return null;
			}
		}

		private bool InitBankLoaded
		{
			get
			{
				return false;
			}
		}

		private Type EventType
		{
			get
			{
				return null;
			}
		}

		public static ConcurrentDictionary<string, WwiseAddressableSoundBank> GetValidBanks()
		{
			return null;
		}

		private static WwiseAddressableSoundBank FindInitBank()
		{
			return null;
		}

		public void UnloadAllBanks(bool clearBankDictionary = true)
		{
		}

		public void ReloadAllBanks()
		{
		}

		public void SetLanguageAndReloadLocalizedBanks(string language, bool parseBanks = true)
		{
		}

		public void LoadInitBank(bool loadAsync = true)
		{
		}

		public void UnloadInitBank()
		{
		}

		public static string GetBankHandleName(WwiseAddressableSoundBank bank)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoadBank_003Ed__32))]
		public Task LoadBank(WwiseAddressableSoundBank bank, bool decodeBank = false, bool saveDecodedBank = false, bool addToBankDictionary = true, bool loadAsync = true)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoadBankAsync_003Ed__33))]
		public Task LoadBankAsync(WwiseAddressableSoundBank bank, AssetReferenceWwiseBankData bankData, bool loadAsync)
		{
			return null;
		}

		public void DoUnloadBank()
		{
		}

		public void UnloadBank(WwiseAddressableSoundBank bank, bool ignoreRefCount = true, bool removeFromBankDictionary = true)
		{
		}

		public bool LoadedBankContainsEvent(string eventName, uint eventId, object eventObject, string methodName, Type[] methodArgTypes, object[] methodArgs)
		{
			return false;
		}

		public void OnAutoBankLoaded(WwiseAddressableSoundBank bank)
		{
		}

		private void FireEventOnBankLoad(WwiseAddressableSoundBank bank, bool skipAutoBank)
		{
		}

		private void OnBankLoaded(WwiseAddressableSoundBank bank)
		{
		}

		~AkAddressableBankManager()
		{
		}
	}
}
