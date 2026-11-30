using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AK.Wwise.Unity.WwiseAddressables;
using UnityEngine;

[Serializable]
public class WwiseEventReference : WwiseObjectReference
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCompleteLoadBank_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public int timeoutms;

		public WwiseEventReference _003C_003E4__this;

		private TaskAwaiter<Task> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CCompleteLoadBankInternal_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public WwiseEventReference _003C_003E4__this;

		private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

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
	private struct _003CLoadAutoBankAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public WwiseEventReference _003C_003E4__this;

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

	[CompilerGenerated]
	private sealed class _003CUnloadAutoBank_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WwiseEventReference _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CUnloadAutoBank_003Ed__18(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	[AkShowOnly]
	public WwiseAddressableSoundBank AutoBank;

	public bool IsInUserDefinedSoundBank;

	private uint m_BankID;

	[NonSerialized]
	public bool IsAutoBankLoaded;

	public override WwiseObjectType WwiseObjectType
	{
		get
		{
			return WwiseObjectType.None;
		}
	}

	private AkBankTypeEnum BankType
	{
		get
		{
			return AkBankTypeEnum.AkBankType_User;
		}
	}

	protected void PostLoadAutoBank(uint bankId)
	{
	}

	[AsyncStateMachine(typeof(_003CCompleteLoadBankInternal_003Ed__9))]
	private Task CompleteLoadBankInternal()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CCompleteLoadBank_003Ed__10))]
	public Task CompleteLoadBank(int timeoutms = 5000)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLoadAutoBankAsync_003Ed__11))]
	public Task LoadAutoBankAsync()
	{
		return null;
	}

	public void OnAutoBankLoaded()
	{
	}

	public void LoadAutoBank()
	{
	}

	public void ReloadAutoBank()
	{
	}

	private void EnableSequence()
	{
	}

	private void OnEnable()
	{
	}

	public void UnloadAutoBankOnSoundEngineTermination()
	{
	}

	[IteratorStateMachine(typeof(_003CUnloadAutoBank_003Ed__18))]
	public IEnumerator UnloadAutoBank()
	{
		return null;
	}

	public void OnDisable()
	{
	}
}
