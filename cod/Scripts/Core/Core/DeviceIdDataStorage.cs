using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.IO;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Value.Format;

namespace Core
{
	public class DeviceIdDataStorage : IDeviceIdDataStorage
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Exception, string>> _003C_003Et__builder;

			public DeviceIdDataStorage _003C_003E4__this;

			private object _003C_003Eu__1;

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

		private readonly IFile _file;

		private readonly IFormat _format;

		public DeviceIdDataStorage(string path, IFile file, IFormat format)
		{
		}

		public IAwaiter<IEither<Exception, bool>> Exist()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoad_003Ed__5))]
		public IAwaiter<IEither<Exception, string>> Load()
		{
			return null;
		}

		public IAwaiter<IEither<Exception, Unit>> Save(string deviceId)
		{
			return null;
		}
	}
}
