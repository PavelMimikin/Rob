using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content;
using Content.ContentWrappers;
using Game.Common;
using Game.Global.Prison;
using Game.Global.Tattoo;
using Inputs;

namespace Game.ScreenContent
{
	public class GlobalScreenLoadedContent : IListLoadedContent
	{
		[CompilerGenerated]
		private sealed class _003CList_003Ed__3 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public GlobalScreenLoadedContent _003C_003E4__this;

			private IEnumerator<TattooUnlockInfoViewDescription> _003C_003E7__wrap1;

			private IEnumerator<ILoadedContent> _003C_003E7__wrap2;

			private IEnumerator<TattooViewDescription> _003C_003E7__wrap3;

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

			private void _003C_003Em__Finally1()
			{
			}

			private void _003C_003Em__Finally2()
			{
			}

			private void _003C_003Em__Finally3()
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

		private readonly GlobalScreenContent _content;

		private DeviceModel _deviceModel;

		public GlobalScreenLoadedContent(DeviceModel deviceModel, GlobalScreenContent content)
		{
		}

		[IteratorStateMachine(typeof(_003CList_003Ed__3))]
		public IEnumerable<ILoadedContent> List()
		{
			return null;
		}
	}
}
