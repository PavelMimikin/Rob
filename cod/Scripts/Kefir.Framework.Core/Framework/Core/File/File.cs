using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.Awaiter;
using Framework.Core.SynchronizationContext;
using Framework.Core.Unit;

namespace Framework.Core.File
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class File : IFile
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass3_0
		{
			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
			public IDeferred<byte[]> deferred;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass3_1
		{
			[System.Runtime.CompilerServices.Nullable(0)]
			public byte[] bytes;

			[System.Runtime.CompilerServices.Nullable(0)]
			public _003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals1;

			internal void _003CLoadFile_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass5_0
		{
			[System.Runtime.CompilerServices.Nullable(0)]
			public IDeferred<Framework.Core.Unit.Unit> deferred;

			internal void _003CSaveFile_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadFile_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
			public IDeferred<byte[]> deferred;

			[System.Runtime.CompilerServices.Nullable(0)]
			public string filePath;

			[System.Runtime.CompilerServices.Nullable(0)]
			private _003C_003Ec__DisplayClass3_1 _003C_003E8__1;

			[System.Runtime.CompilerServices.Nullable(0)]
			public File _003C_003E4__this;

			[System.Runtime.CompilerServices.Nullable(0)]
			private _003C_003Ec__DisplayClass3_0 _003C_003E8__2;

			[System.Runtime.CompilerServices.Nullable(0)]
			private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSaveFile_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[System.Runtime.CompilerServices.Nullable(0)]
			public IDeferred<Framework.Core.Unit.Unit> deferred;

			[System.Runtime.CompilerServices.Nullable(0)]
			public string filePath;

			[System.Runtime.CompilerServices.Nullable(0)]
			public byte[] bytes;

			[System.Runtime.CompilerServices.Nullable(0)]
			public File _003C_003E4__this;

			[System.Runtime.CompilerServices.Nullable(0)]
			private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private readonly IActionQueue _queue;

		public File(IActionQueue queue)
		{
		}

		public IAwaiter<byte[]> Load(string filePath)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoadFile_003Ed__3))]
		private void LoadFile(string filePath, IDeferred<byte[]> deferred)
		{
		}

		public IAwaiter<Framework.Core.Unit.Unit> Save(string filePath, byte[] bytes)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSaveFile_003Ed__5))]
		private void SaveFile(string filePath, byte[] bytes, IDeferred<Framework.Core.Unit.Unit> deferred)
		{
		}

		public void Delete(string filePath)
		{
		}

		public bool Exists(string filePath)
		{
			return false;
		}

		private void Enqueue(Action command)
		{
		}
	}
}
