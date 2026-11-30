using System;
using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Models.References.Character.Customizer;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Entities.BattleCharacter
{
	[Serializable]
	public class CharacterSexViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _characterView;

		[field: SerializeField]
		public IdentifiedProperty<CharacterSexDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Switch Gender { get; private set; }

		public PooledLoadedComponentContent<BattleCharacterEntityView> CharacterView { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
