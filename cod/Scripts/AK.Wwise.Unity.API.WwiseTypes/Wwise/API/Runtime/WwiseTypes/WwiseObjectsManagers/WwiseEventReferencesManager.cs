using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Wwise.API.Runtime.WwiseTypes.WwiseObjectsManagers
{
	public class WwiseEventReferencesManager
	{
		[CompilerGenerated]
		private sealed class _003CSetLanguageAndReloadLocalizedBanks_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WwiseEventReferencesManager _003C_003E4__this;

			public List<string> eventNames;

			public string language;

			private List<WwiseEventReference> _003CeventReferences_003E5__2;

			private IEnumerator<WwiseEventReference> _003C_003E7__wrap2;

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
			public _003CSetLanguageAndReloadLocalizedBanks_003Ed__7(int _003C_003E1__state)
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
		}

		private ConcurrentDictionary<string, WwiseEventReference> m_wwiseEventReferences;

		private static WwiseEventReferencesManager instance;

		public static WwiseEventReferencesManager Instance
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public void AddReference(WwiseEventReference eventReference)
		{
		}

		public void RemoveReference(WwiseEventReference eventReference)
		{
		}

		[IteratorStateMachine(typeof(_003CSetLanguageAndReloadLocalizedBanks_003Ed__7))]
		public IEnumerator SetLanguageAndReloadLocalizedBanks(string language, List<string> eventNames = null)
		{
			return null;
		}
	}
}
