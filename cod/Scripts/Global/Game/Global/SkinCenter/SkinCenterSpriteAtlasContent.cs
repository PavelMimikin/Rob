using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content;
using Content.ContentWrappers;
using Game.Common;
using Game.Global.SkinCenter.ViewDescriptions.Character;

namespace Game.Global.SkinCenter
{
	public class SkinCenterSpriteAtlasContent : IListLoadedContent, IEnumerable<ILoadedContent>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CList_003Ed__2 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public SkinCenterSpriteAtlasContent _003C_003E4__this;

			private CustomizerViewDescription _003Ccustomizer_003E5__2;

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
			public _003CList_003Ed__2(int _003C_003E1__state)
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

		private readonly GlobalScreenContent _globalScreenContent;

		public SkinCenterSpriteAtlasContent(GlobalScreenContent globalScreenContent)
		{
		}

		[IteratorStateMachine(typeof(_003CList_003Ed__2))]
		public IEnumerable<ILoadedContent> List()
		{
			return null;
		}

		public IEnumerator<ILoadedContent> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
