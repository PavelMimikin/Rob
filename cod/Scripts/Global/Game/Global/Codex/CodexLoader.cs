using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Game.Global.Codex.Views;

namespace Game.Global.Codex
{
	public class CodexLoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCombine_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Task currentTask;

			public CancellationToken token;

			public Func<Task> newTask;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadAsync_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CodexPageView view;

			public CodexTip[] tips;

			public CodexLoader _003C_003E4__this;

			public CancellationToken token;

			private int _003Ccount_003E5__2;

			private CodexTip[] _003C_003E7__wrap2;

			private int _003C_003E7__wrap3;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUnloadAsync_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Task task;

			public CodexLoader _003C_003E4__this;

			public CodexPageView view;

			private TaskAwaiter _003C_003Eu__1;

			private HashSet<CodexTip[]>.Enumerator _003C_003E7__wrap1;

			private CodexTip[] _003C_003E7__wrap2;

			private int _003C_003E7__wrap3;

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

		private readonly HashSet<CodexTip[]> _loadedTips;

		private CancellationTokenSource _cancellationTokenSource;

		private Task _task;

		[CompilerGenerated]
		private static readonly CodexLoader _003CGet_003Ek__BackingField;

		public static CodexLoader Get
		{
			[CompilerGenerated]
			get
			{
				return _003CGet_003Ek__BackingField;
			}
		}

		private CodexLoader()
		{
		}

		public void Load(CodexPageView view, CodexTip[] tips)
		{
		}

		public void Unload(CodexPageView view)
		{
		}

		[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__9))]
		private Task LoadAsync(CancellationToken token, CodexPageView view, CodexTip[] tips)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUnloadAsync_003Ed__10))]
		private Task UnloadAsync(Task task, CodexPageView view)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCombine_003Ed__11))]
		private Task Combine(CancellationToken token, Task currentTask, Func<Task> newTask)
		{
			return null;
		}
	}
}
