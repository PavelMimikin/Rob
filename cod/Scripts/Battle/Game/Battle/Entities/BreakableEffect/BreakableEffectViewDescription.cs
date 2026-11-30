using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AK.Wwise;
using Content.ContentWrappers;
using Framework.Core.Identified;
using Game.Battle.EntityModel.BreakableColliderSet;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Entities.BreakableEffect
{
	[CreateAssetMenu(fileName = "BreakableEffectDescription", menuName = "ScriptableObjects/BreakableEffects/BreakableEffectDescription")]
	public class BreakableEffectViewDescription : ScriptableObject, IIdentified, ISerializationCallbackReceiver
	{
		[CompilerGenerated]
		private sealed class _003CGetContentToLoad_003Ed__38 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public BreakableEffectViewDescription _003C_003E4__this;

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
			public _003CGetContentToLoad_003Ed__38(int _003C_003E1__state)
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
		private string _id;

		[SerializeField]
		private AssetReference _breakableVfx;

		[SerializeField]
		private AssetReference _animation;

		[SerializeField]
		private AssetReference _postAnimation;

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Event BreakSound { get; private set; }

		[field: SerializeField]
		public int AnimationDestroyTime { get; private set; }

		[field: Space]
		[field: SerializeField]
		public BreakableEffectBreakByType BreakableByMask { get; private set; }

		public PooledLoadedComponentContent<CompositeBreakableAnimationView> Animation { get; private set; }

		public PooledLoadedComponentContent<CompositeBreakableAnimationView> PostAnimation { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> BreakableVfx { get; private set; }

		public bool HasAnimation
		{
			get
			{
				return false;
			}
		}

		public bool HasPostAnimation
		{
			get
			{
				return false;
			}
		}

		public bool HasVfx
		{
			get
			{
				return false;
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		[IteratorStateMachine(typeof(_003CGetContentToLoad_003Ed__38))]
		public IEnumerable<ILoadedContent> GetContentToLoad()
		{
			return null;
		}
	}
}
