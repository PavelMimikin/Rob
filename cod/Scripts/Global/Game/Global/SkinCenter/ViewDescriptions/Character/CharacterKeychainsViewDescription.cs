using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.SkinCenter.ViewDescriptions.Character.Contents;
using Models.References.Character.Customizer;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterKeychainsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/KeychainsViewDescription")]
	public class CharacterKeychainsViewDescription : SkinCenterCellViewDescriptions<CharacterKeychainDescription, CharacterKeychainViewDescription>
	{
		[CompilerGenerated]
		private sealed class _003CGetContentToLoad_003Ed__9 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public CharacterKeychainsViewDescription _003C_003E4__this;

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
			public _003CGetContentToLoad_003Ed__9(int _003C_003E1__state)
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
		public AssetReferenceT<CharacterKeychainMeshesContent> _meshesContent;

		[field: SerializeField]
		public SkinCenterEmptyCellViewDescription EmptyCell { get; private set; }

		public NotInstantiateLoadedContent<CharacterKeychainMeshesContent> Content { get; private set; }

		[IteratorStateMachine(typeof(_003CGetContentToLoad_003Ed__9))]
		public IEnumerable<ILoadedContent> GetContentToLoad()
		{
			return null;
		}

		protected override void AfterDeserialize()
		{
		}
	}
}
