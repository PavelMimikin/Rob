using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content;
using Content.ContentWrappers;
using Game.Global;
using Game.MainMenu;

namespace Game.ScreenContent
{
	public class MainMenuScreenLoadedContent : IListLoadedContent
	{
		[CompilerGenerated]
		private sealed class _003CList_003Ed__3 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public MainMenuScreenLoadedContent _003C_003E4__this;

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
			public _003CList_003Ed__3(int _003C_003E1__state)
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

		private readonly GlobalModel _globalModel;

		private readonly MainMenuScreenContent _content;

		public MainMenuScreenLoadedContent(GlobalModel globalModel, MainMenuScreenContent content)
		{
		}

		[IteratorStateMachine(typeof(_003CList_003Ed__3))]
		public IEnumerable<ILoadedContent> List()
		{
			return null;
		}
	}
}
