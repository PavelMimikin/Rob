using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommunityToolkit.HighPerformance.Buffers;
using Framework.Analytics.AnalyticsRequest;
using Framework.Core.Now;
using Framework.Utility.AppInfo;
using Framework.Utility.Sink;

namespace Framework.Analytics.Analytics
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Analytics : IAnalytics
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWrite_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[System.Runtime.CompilerServices.Nullable(0)]
			public Analytics _003C_003E4__this;

			[System.Runtime.CompilerServices.Nullable(0)]
			public ArrayPoolBufferWriter<byte> buffer;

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
			private void SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int _bufferCapacity = 1400;

		private readonly AppInfo _appInfo;

		private readonly ISink _sink;

		private readonly INow _now;

		public Analytics(AppInfo appInfo, ISink sink, INow now)
		{
		}

		public void Send<T>(T request) where T : IAnalyticsRequest
		{
		}

		[AsyncStateMachine(typeof(_003CWrite_003Ed__6))]
		private void Write(ArrayPoolBufferWriter<byte> buffer)
		{
		}
	}
}
