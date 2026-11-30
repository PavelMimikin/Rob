using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using Models.References.Tattoo;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class CharacterTattooSetViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified
	{
		[CompilerGenerated]
		private sealed class _003CGetContentToLoad_003Ed__30 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public CharacterTattooSetViewDescription _003C_003E4__this;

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
			public _003CGetContentToLoad_003Ed__30(int _003C_003E1__state)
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
		public AssetReferenceT<Texture2D> _texture;

		[SerializeField]
		private AssetReferenceSprite _icon;

		[field: SerializeField]
		public IdentifiedProperty<TattooDescription> Identified { get; private set; }

		[field: SerializeField]
		public bool Empty { get; private set; }

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public NotInstantiateLoadedContent<Texture2D> Texture { get; private set; }

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public bool CanInteractWithSkin()
		{
			return false;
		}

		public LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetContentToLoad_003Ed__30))]
		public IEnumerable<ILoadedContent> GetContentToLoad()
		{
			return null;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
