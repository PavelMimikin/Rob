using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utils.ShaderWarmup;

public class ShaderWarmupCoroutineHost : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CGuard_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IEnumerator routine;

		public ShaderWarmupCoroutineHost _003C_003E4__this;

		private Stack<IEnumerator> _003Cstack_003E5__2;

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
		public _003CGuard_003Ed__9(int _003C_003E1__state)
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

	[CompilerGenerated]
	private Action m_Destroyed;

	[CompilerGenerated]
	private Action m_Failed;

	public event Action Destroyed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action Failed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static ShaderWarmupCoroutineHost Create(string name)
	{
		return null;
	}

	public void Run(IEnumerator routine)
	{
	}

	public void Dispose()
	{
	}

	[IteratorStateMachine(typeof(_003CGuard_003Ed__9))]
	private IEnumerator Guard(IEnumerator routine)
	{
		return null;
	}

	private static void Unwind(Stack<IEnumerator> stack)
	{
	}

	private void OnDestroy()
	{
	}
}
