using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.FirstAidCabinet;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.EntityModel.FirstAidCabinet
{
	[Serializable]
	public class FirstAidCabinetViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _view;

		[field: SerializeField]
		public IdentifiedProperty<FirstAidCabinetDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public PooledLoadedComponentContent<FirstAidCabinetView> View { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
