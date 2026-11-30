using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.ParticleEffect
{
	[Serializable]
	public class ParticleEffectViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[CompilerGenerated]
		private sealed class _003CGetContentToLoad_003Ed__13 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public ParticleEffectViewDescription _003C_003E4__this;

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
			public _003CGetContentToLoad_003Ed__13(int _003C_003E1__state)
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

		[SerializeField]
		private AssetReference _particleEffect;

		[field: SerializeField]
		public IdentifiedProperty<ParticleEffectDescription> Identified { get; private set; }

		public PooledLoadedComponentContent<ParticleEffectAnimationView> ParticleEffect { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		[IteratorStateMachine(typeof(_003CGetContentToLoad_003Ed__13))]
		public IEnumerable<ILoadedContent> GetContentToLoad()
		{
			return null;
		}
	}
}
