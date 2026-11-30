using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.Builder;
using Models.References.Plot;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Plot
{
	[Serializable]
	public class PlotSchemeViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _plotView;

		[SerializeField]
		private AssetReference _mapView;

		[field: SerializeField]
		public IdentifiedProperty<PlotSchemeDescription> Identified { get; private set; }

		public LoadedComponentContent<PlotView> PlotView { get; private set; }

		public LoadedComponentContent<Renderer> MapView { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription MainBuildingSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription CompoundWallSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription OutbuildingSlots { get; private set; }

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
