using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Utility.AppInfo;
using Framework.Utility.ProfilerEvent;
using Framework.Utility.ProfilerFormatter;
using Framework.Utility.Sink;

namespace Framework.Utility.ProfilerConsumer;

public class SinkProfilerConsumer : IProfilerConsumer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWrite_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public SinkProfilerConsumer _003C_003E4__this;

		public IMemoryOwner<byte> message;

		private ConfiguredValueTaskAwaiter _003C_003Eu__1;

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

	private readonly Framework.Utility.AppInfo.AppInfo _appInfo;

	private readonly ISink _sink;

	private readonly IProfilerFormatter _formatter;

	public SinkProfilerConsumer(Framework.Utility.AppInfo.AppInfo appInfo, ISink sink, IProfilerFormatter formatter)
	{
	}

	public void Consume(IProfilerEvent profilerEvent)
	{
	}

	[AsyncStateMachine(typeof(_003CWrite_003Ed__5))]
	private void Write(IMemoryOwner<byte> message)
	{
	}
}
