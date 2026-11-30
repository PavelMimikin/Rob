using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class UMXCompositeCommand : UMXModelerCommandBase, ICommandGroup
	{
		[CompilerGenerated]
		private sealed class _003CTripolygon_002DUModelerX_002DRuntime_002DICommandGroup_002Dget_Commands_003Ed__12 : IEnumerable<ICommand>, IEnumerable, IEnumerator<ICommand>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ICommand _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public UMXCompositeCommand _003C_003E4__this;

			private List<ICommand>.Enumerator _003C_003E7__wrap1;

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
			public _003CTripolygon_002DUModelerX_002DRuntime_002DICommandGroup_002Dget_Commands_003Ed__12(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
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
		private List<ICommand> commandList;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		protected List<ICommand> CommandList
		{
			get
			{
				return null;
			}
		}

		IEnumerable<ICommand> ICommandGroup.Commands
		{
			[IteratorStateMachine(typeof(_003CTripolygon_002DUModelerX_002DRuntime_002DICommandGroup_002Dget_Commands_003Ed__12))]
			get
			{
				return null;
			}
		}

		public UMXCompositeCommand()
		{
		}

		protected void ExecuteAndAddCommand(ICommand command)
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected abstract void ExecuteCommandsImpl();

		public override void EnqueueLateEdMeshBuilding()
		{
		}
	}
}
