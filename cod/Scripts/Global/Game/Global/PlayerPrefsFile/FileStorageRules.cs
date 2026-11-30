using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Framework.Core.Either;
using Framework.Value.Values;

namespace Game.Global.PlayerPrefsFile
{
	public static class FileStorageRules
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDeserializeFromStorage_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public ValueFileStorage storage;

			public ISerializedModel serializedModel;

			private TaskAwaiter<IEither<Exception, IValue>> _003C_003Eu__1;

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

		[AsyncStateMachine(typeof(_003CDeserializeFromStorage_003Ed__0))]
		public static Task<bool> DeserializeFromStorage(ISerializedModel serializedModel, ValueFileStorage storage)
		{
			return null;
		}

		private static void Delete(ISerializedModel serializedModel, ValueFileStorage storage)
		{
		}
	}
}
