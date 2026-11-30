using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Game.Global.SkinCenter.ViewDescriptions.Character.Contents;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class LODCharacterHairByMaskViewDescription : ISerializationCallbackReceiver
	{
		[CompilerGenerated]
		private sealed class _003CGetContentToLoad_003Ed__17 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public LODCharacterHairByMaskViewDescription _003C_003E4__this;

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
			public _003CGetContentToLoad_003Ed__17(int _003C_003E1__state)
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

		[HideInInspector]
		[SerializeField]
		private string _id;

		[SerializeField]
		public AssetReferenceT<CharacterHairMaterialsContent> _materialsContent;

		[SerializeField]
		public AssetReferenceT<CharacterMeshLodsContent> _meshesContent;

		[field: SerializeField]
		public MaskType MaskType { get; private set; }

		public NotInstantiateLoadedContent<CharacterHairMaterialsContent> MaterialsContent { get; private set; }

		public NotInstantiateLoadedContent<CharacterMeshLodsContent> MeshesContent { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		[IteratorStateMachine(typeof(_003CGetContentToLoad_003Ed__17))]
		public IEnumerable<ILoadedContent> GetContentToLoad()
		{
			return null;
		}
	}
}
