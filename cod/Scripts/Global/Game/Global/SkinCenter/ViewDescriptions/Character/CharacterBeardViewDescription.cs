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
using Game.Global.SkinCenter.ViewDescriptions.Character.Contents;
using Kefir.InspectorAttributes;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class CharacterBeardViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified
	{
		[CompilerGenerated]
		private sealed class _003CGetContentToLoad_003Ed__47 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public CharacterBeardViewDescription _003C_003E4__this;

			private string headId;

			public string _003C_003E3__headId;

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

		[TooltipIcon("Ссылка на материалы бороды и щетины", null)]
		[SerializeField]
		public AssetReferenceT<CharacterBeardMaterialsContent> _materialsContent;

		[SerializeField]
		private AssetReferenceSprite _icon;

		[SerializeField]
		private List<CharacterBeardByHeadViewDescription> _list;

		private readonly Dictionary<string, CharacterBeardByHeadViewDescription> _dictionary;

		[field: SerializeField]
		public IdentifiedProperty<CharacterBeardDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public bool Empty { get; private set; }

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public ReadOnlyCollection<CharacterBeardByHeadViewDescription> List { get; private set; }

		[field: SerializeField]
		public bool HasExtraColor { get; private set; }

		public CharacterBeardByHeadViewDescription this[CharacterHeadDescription description]
		{
			get
			{
				return null;
			}
		}

		public CharacterBeardByHeadViewDescription this[string id]
		{
			get
			{
				return null;
			}
		}

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		public NotInstantiateLoadedContent<CharacterBeardMaterialsContent> MaterialsContent { get; private set; }

		public LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData)
		{
			return null;
		}

		public bool TryGetValue(string id, out CharacterBeardByHeadViewDescription beard)
		{
			beard = null;
			return false;
		}

		public bool CanInteractWithSkin()
		{
			return false;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		[IteratorStateMachine(typeof(_003CGetContentToLoad_003Ed__47))]
		public IEnumerable<ILoadedContent> GetContentToLoad(string headId)
		{
			return null;
		}
	}
}
