using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Dependencies.Providers;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Platforms;

internal sealed class Platform : IPlatform, IReleasable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetDisplayInfo_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<DisplayInfo> _003C_003Et__builder;

		public Platform _003C_003E4__this;

		private long _003Cwidth_003E5__2;

		private string _003Cresolution_003E5__3;

		private TaskAwaiter<long> _003C_003Eu__1;

		private DisplayInfo _003C_003E7__wrap3;

		private DisplayInfo _003C_003E7__wrap4;

		private DisplayInfo _003C_003E7__wrap5;

		private TaskAwaiter<double> _003C_003Eu__2;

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

	private readonly IApplicationProvider applicationProvider;

	private readonly IDeviceProvider deviceProvider;

	private readonly IDisplayProvider displayProvider;

	private readonly ILifecycleProvider lifecycleProvider;

	private bool initialized;

	[CompilerGenerated]
	private Action m_OnApplicationStart;

	[CompilerGenerated]
	private Action m_OnApplicationEnterForeground;

	[CompilerGenerated]
	private Action m_OnApplicationEnterBackground;

	[CompilerGenerated]
	private Action m_OnApplicationStop;

	public event Action OnApplicationStart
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

	public event Action OnApplicationEnterForeground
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

	public event Action OnApplicationEnterBackground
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

	public event Action OnApplicationStop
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

	public Platform(IApplicationProvider applicationProvider, IDeviceProvider deviceProvider, IDisplayProvider displayProvider, ILifecycleProvider lifecycleProvider)
	{
	}

	public void Release()
	{
	}

	public void Initialize()
	{
	}

	public ApplicationInfo GetApplicationInfo()
	{
		return null;
	}

	public DeviceInfo GetDeviceInfo()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetDisplayInfo_003Ed__22))]
	public Task<DisplayInfo> GetDisplayInfo()
	{
		return null;
	}

	public void CoppaControlEnable()
	{
	}

	public bool ValidateReadinessForInitialization()
	{
		return false;
	}

	private void ApplicationStartEventHandler()
	{
	}

	private void ApplicationEnterForegroundEventHandler()
	{
	}

	private void ApplicationEnterBackgroundEventHandler()
	{
	}

	private void ApplicationStopEventHandler()
	{
	}
}
