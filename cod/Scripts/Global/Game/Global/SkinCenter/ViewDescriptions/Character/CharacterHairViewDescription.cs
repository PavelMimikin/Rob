using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Kefir.InspectorAttributes;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class CharacterHairViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified
	{
		[CompilerGenerated]
		private sealed class _003CGetContentToLoad_003Ed__47 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public CharacterHairViewDescription _003C_003E4__this;

			private MaskType type;

			public MaskType _003C_003E3__type;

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
			public _003CGetContentToLoad_003Ed__47(int _003C_003E1__state)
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

		[SerializeField]
		private List<LODCharacterHairByMaskViewDescription> _hairsByMasks;

		private readonly Dictionary<MaskType, LODCharacterHairByMaskViewDescription> _lodsByMaskType;

		[SerializeField]
		private AssetReferenceT<Material> _baldMaterial;

		[SerializeField]
		private AssetReferenceSprite _icon;

		[field: SerializeField]
		public IdentifiedProperty<CharacterHairDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[TooltipIcon("Заменить иконку в скинцентре на крестик", null)]
		[field: SerializeField]
		public bool Empty { get; private set; }

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public bool HasExtraColor { get; private set; }

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		public NotInstantiateLoadedContent<Material> BaldMaterialContent { get; private set; }

		public AssetReferenceT<Material> BaldMaterial
		{
			get
			{
				return null;
			}
		}

		public ReadOnlyCollection<LODCharacterHairByMaskViewDescription> HairsByMasks { get; private set; }

		public LODCharacterHairByMaskViewDescription this[MaskType type]
		{
			get
			{
				return null;
			}
		}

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

		public bool TryGetValue(MaskType type, out LODCharacterHairByMaskViewDescription hairsByMask)
		{
			hairsByMask = null;
			return false;
		}

		[IteratorStateMachine(typeof(_003CGetContentToLoad_003Ed__47))]
		public IEnumerable<ILoadedContent> GetContentToLoad(MaskType type)
		{
			return null;
		}
	}
}
