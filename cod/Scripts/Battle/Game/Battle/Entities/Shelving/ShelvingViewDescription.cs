using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.Shelving;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Shelving
{
	[Serializable]
	public class ShelvingViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[SerializeField]
		private AssetReference _view;

		[field: SerializeField]
		public IdentifiedProperty<ShelvingDescription> Identified { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public List<Vector3> CargoSlotLocalPositions { get; private set; }

		[field: SerializeField]
		public List<Quaternion> CargoSlotLocalRotations { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public ILoadedContent[] Content { get; private set; }

		public LoadedComponentContent<ShelvingEntityView> View { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
