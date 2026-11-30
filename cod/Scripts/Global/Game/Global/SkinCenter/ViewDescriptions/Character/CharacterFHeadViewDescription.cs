using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.SkinCenter.ViewDescriptions.Character.Contents;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class CharacterFHeadViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified, ISkinCenterSkinCellWithColorViewDescription
	{
		[CompilerGenerated]
		private sealed class _003CGetContentToLoad_003Ed__62 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public CharacterFHeadViewDescription _003C_003E4__this;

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
			public _003CGetContentToLoad_003Ed__62(int _003C_003E1__state)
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
		public AssetReferenceT<CharacterHeadContent> _content;

		[SerializeField]
		private AssetReferenceSprite _icon;

		[field: SerializeField]
		public IdentifiedProperty<CharacterFHeadDescription> Identified { get; private set; }

		[field: SerializeField]
		public CharacterSkinColorsViewDescription SkinColors { get; private set; }

		public bool Empty
		{
			get
			{
				return false;
			}
		}

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public NotInstantiateLoadedContent<CharacterHeadContent> Content { get; private set; }

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		[field: SerializeField]
		public Vector3 EyeLeft { get; private set; }

		[field: SerializeField]
		public Vector3 EyeRight { get; private set; }

		[field: SerializeField]
		public Vector3 EyelidPositionOffset { get; private set; }

		[field: Header("Skin Center Pose")]
		[field: SerializeField]
		public Quaternion NeckRotationOffset { get; private set; }

		[field: SerializeField]
		public Quaternion HeadRotationOffset { get; private set; }

		[field: SerializeField]
		public Vector3 EyesLookAtOffset { get; private set; }

		[field: SerializeField]
		public Vector3 EyelidsLookAtOffset { get; private set; }

		public LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData)
		{
			return null;
		}

		public bool CanInteractWithSkin()
		{
			return false;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		[IteratorStateMachine(typeof(_003CGetContentToLoad_003Ed__62))]
		public IEnumerable<ILoadedContent> GetContentToLoad()
		{
			return null;
		}
	}
}
