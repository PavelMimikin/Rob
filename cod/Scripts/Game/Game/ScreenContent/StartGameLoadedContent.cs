using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content;
using Content.ContentWrappers;
using Game.Battle;
using Game.Global;

namespace Game.ScreenContent
{
	public class StartGameLoadedContent : IListLoadedContent
	{
		[CompilerGenerated]
		private sealed class _003CList_003Ed__5 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public StartGameLoadedContent _003C_003E4__this;

			private IEnumerator<ILoadedContent> _003C_003E7__wrap1;

			ILoadedContent IEnumerator<ILoadedContent>.Current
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
			public _003CList_003Ed__5(int _003C_003E1__state)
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
			IEnumerator<ILoadedContent> IEnumerable<ILoadedContent>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private readonly BattleScreenLoadedContent _battleScreenLoadedContent;

		private readonly BattleScreenContent _battleContent;

		private readonly GlobalModel _globalModel;

		private readonly StartGameScreenContent _startGameScreenContent;

		public StartGameLoadedContent(BattleScreenLoadedContent battleScreenLoadedContent, BattleScreenContent battleContent, GlobalModel globalModel, StartGameScreenContent startGameScreenContent)
		{
		}

		[IteratorStateMachine(typeof(_003CList_003Ed__5))]
		public IEnumerable<ILoadedContent> List()
		{
			return null;
		}
	}
}
