using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Migrations
{
	internal class SdkMigration : ISdkMigration, IReleasable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryMigrateSdk_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public string appKey;

			public SdkMigration _003C_003E4__this;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private TaskAwaiter<DeviceMigrationData> _003C_003Eu__2;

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

		private ISdkMigrationReader sdkMigrationReader;

		private ISdkMigrationWriter sdkMigrationWriter;

		public SdkMigration(ISdkMigrationReader sdkMigrationReader, ISdkMigrationWriter sdkMigrationWriter)
		{
		}

		public void Release()
		{
		}

		[AsyncStateMachine(typeof(_003CTryMigrateSdk_003Ed__4))]
		public Task TryMigrateSdk(string appKey)
		{
			return null;
		}
	}
}
