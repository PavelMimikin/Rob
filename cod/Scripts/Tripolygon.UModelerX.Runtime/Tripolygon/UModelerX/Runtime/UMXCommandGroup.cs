using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UMXCommandGroup : UMXCommand, ICommandGroup, ICommandPrefabModels
	{
		[CompilerGenerated]
		private sealed class _003CTripolygon_002DUModelerX_002DRuntime_002DICommandGroup_002Dget_Commands_003Ed__11 : IEnumerable<ICommand>, IEnumerable, IEnumerator<ICommand>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ICommand _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public UMXCommandGroup _003C_003E4__this;

			private ICommand[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			ICommand IEnumerator<ICommand>.Current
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
			public _003CTripolygon_002DUModelerX_002DRuntime_002DICommandGroup_002Dget_Commands_003Ed__11(int _003C_003E1__state)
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

			[DebuggerHidden]
			IEnumerator<ICommand> IEnumerable<ICommand>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[SerializeReference]
		private ICommand[] commands;

		[SerializeField]
		private int executionCount;

		public ICommand[] Commands
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		IEnumerable<ICommand> ICommandGroup.Commands
		{
			[IteratorStateMachine(typeof(_003CTripolygon_002DUModelerX_002DRuntime_002DICommandGroup_002Dget_Commands_003Ed__11))]
			get
			{
				return null;
			}
		}

		public UMXCommandGroup()
		{
		}

		public UMXCommandGroup(params ICommand[] commands)
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		int[] ICommandPrefabModels.GetPrefabModelers()
		{
			return null;
		}
	}
}
