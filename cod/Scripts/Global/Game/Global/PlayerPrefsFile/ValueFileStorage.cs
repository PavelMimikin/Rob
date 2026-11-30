using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Framework.Core.Either;
using Framework.Core.Maybe;
using Framework.Value.Format;
using Framework.Value.Values;

namespace Game.Global.PlayerPrefsFile
{
	public class ValueFileStorage
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRead_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<IEither<Exception, IValue>> _003C_003Et__builder;

			public ValueFileStorage _003C_003E4__this;

			private TaskAwaiter<IEither<Exception, byte[]>> _003C_003Eu__1;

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
		private struct _003CWrite_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Maybe<Exception>> _003C_003Et__builder;

			public ValueFileStorage _003C_003E4__this;

			public IValue value;

			private TaskAwaiter<Maybe<Exception>> _003C_003Eu__1;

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

		private readonly IFileStorage _fileStorage;

		private readonly IFormat _format;

		public ValueFileStorage(IFileStorage fileStorage, IFormat format)
		{
		}

		public bool Exist()
		{
			return false;
		}

		public Maybe<Exception> Delete()
		{
			return default(Maybe<Exception>);
		}

		[AsyncStateMachine(typeof(_003CRead_003Ed__5))]
		public Task<IEither<Exception, IValue>> Read()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CWrite_003Ed__6))]
		public Task<Maybe<Exception>> Write(IValue value)
		{
			return null;
		}
	}
}
