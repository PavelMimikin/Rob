using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DevToDev.Analytics.ABTest
{
	public sealed class DTDRemoteConfigCollection : IEnumerable<KeyValuePair<string, DTDRemoteConfigValue>>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CEnumerateMerged_003Ed__10 : IEnumerable<KeyValuePair<string, DTDRemoteConfigValue>>, IEnumerable, IEnumerator<KeyValuePair<string, DTDRemoteConfigValue>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private KeyValuePair<string, DTDRemoteConfigValue> _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public DTDRemoteConfigCollection _003C_003E4__this;

			private HashSet<string> _003Cseen_003E5__2;

			private Dictionary<string, DTDRemoteConfigValue>.Enumerator _003C_003E7__wrap2;

			KeyValuePair<string, DTDRemoteConfigValue> IEnumerator<KeyValuePair<string, DTDRemoteConfigValue>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(KeyValuePair<string, DTDRemoteConfigValue>);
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
			public _003CEnumerateMerged_003Ed__10(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<KeyValuePair<string, DTDRemoteConfigValue>> IEnumerable<KeyValuePair<string, DTDRemoteConfigValue>>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private Dictionary<string, DTDRemoteConfigValue> remoteConfig;

		private Dictionary<string, DTDRemoteConfigValue> testExperimentConfig;

		private Dictionary<string, object> defaults;

		public DTDRemoteConfigValue this[string key]
		{
			get
			{
				return null;
			}
		}

		public ICollection<string> Keys
		{
			get
			{
				return null;
			}
		}

		public ICollection<DTDRemoteConfigValue> Values
		{
			get
			{
				return null;
			}
		}

		public int Size
		{
			get
			{
				return 0;
			}
		}

		internal Dictionary<string, object> GetDefaults()
		{
			return null;
		}

		internal void SetRemoteConfig(Dictionary<string, DTDRemoteConfigValue> config)
		{
		}

		internal void SetTestExperimentConfig(Dictionary<string, DTDRemoteConfigValue> config)
		{
		}

		internal void ResetTestExperimentConfig()
		{
		}

		internal void Reset()
		{
		}

		internal void SetDefaults(Dictionary<string, object> userDefaults)
		{
		}

		public IEnumerator<KeyValuePair<string, DTDRemoteConfigValue>> GetEnumerator()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CEnumerateMerged_003Ed__10))]
		private IEnumerable<KeyValuePair<string, DTDRemoteConfigValue>> EnumerateMerged()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public bool HasKey(string key)
		{
			return false;
		}

		public bool ContainsKey(string key)
		{
			return false;
		}

		public bool ContainsValue(DTDRemoteConfigValue value)
		{
			return false;
		}

		public bool IsEmpty()
		{
			return false;
		}
	}
}
