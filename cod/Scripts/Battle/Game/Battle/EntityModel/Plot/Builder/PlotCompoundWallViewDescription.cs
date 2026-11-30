using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.Entities.Plot.Builder;
using Models.References.Builder;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Plot.Builder
{
	[Serializable]
	public class PlotCompoundWallViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _view;

		[SerializeField]
		private AssetReference _mapView;

		[field: SerializeField]
		public IdentifiedProperty<CompoundWallDescription> Identified { get; private set; }

		public LoadedComponentContent<PlotCompoundWallView> View { get; private set; }

		public LoadedComponentContent<Renderer> MapView { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public ILoadedContent[] Content { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
