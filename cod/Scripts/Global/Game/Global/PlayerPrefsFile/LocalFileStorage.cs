using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Framework.Core.Either;
using Framework.Core.Maybe;

namespace Game.Global.PlayerPrefsFile
{
	public class LocalFileStorage : IFileStorage
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRead_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<IEither<Exception, byte[]>> _003C_003Et__builder;

			public LocalFileStorage _003C_003E4__this;

			private TaskAwaiter<byte[]> _003C_003Eu__1;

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
		private struct _003CWrite_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Maybe<Exception>> _003C_003Et__builder;

			public LocalFileStorage _003C_003E4__this;

			public byte[] value;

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

		private readonly string _path;

		public LocalFileStorage(string path)
		{
		}

		public bool Exist()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CRead_003Ed__3))]
		public Task<IEither<Exception, byte[]>> Read()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CWrite_003Ed__4))]
		public Task<Maybe<Exception>> Write(byte[] value)
		{
			return null;
		}

		public Maybe<Exception> Delete()
		{
			return default(Maybe<Exception>);
		}
	}
}
