using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.Roulette;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Roulette
{
	[Serializable]
	public class RouletteChipViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _view;

		[field: SerializeField]
		public IdentifiedProperty<RouletteChipDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString CountLabel { get; private set; }

		public PooledLoadedComponentContent<ChipView> View { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
