using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Domain.Entries.Analytics;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Platforms;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal class DeviceService : IDeviceService, IReleasable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetDisplayInfo_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<DisplayInfo> _003C_003Et__builder;

			public DeviceService _003C_003E4__this;

			private ConfiguredTaskAwaitable<DisplayInfo>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private IStateManager stateManager;

		private IRepository<DeviceIdentifiersEntry> deviceIdentifiersRepository;

		private IPlatform platform;

		private IRepository<SdkToolsEntry> sdkToolsRepository;

		public DeviceService(IStateManager stateManager, IRepository<DeviceIdentifiersEntry> deviceIdentifiersRepository, IPlatform platform, ICoppaManager coppaManager, IRepository<SdkToolsEntry> sdkToolsRepository)
		{
		}

		public void CoppaControlEnable()
		{
		}

		public bool TryUpdateDeviceId()
		{
			return false;
		}

		public string GetDeviceId()
		{
			return null;
		}

		public string GetUuid()
		{
			return null;
		}

		public DeviceInfo GetDeviceInfo()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetDisplayInfo_003Ed__10))]
		public Task<DisplayInfo> GetDisplayInfo()
		{
			return null;
		}

		public void Release()
		{
		}

		public SdkVersions CheckSdkVersionChanges()
		{
			return null;
		}
	}
}
