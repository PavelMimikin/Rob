using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.CargoProductionWorkbench;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.EntityModel.Plot.Builder
{
	[Serializable]
	public class MethLaboratoryViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[SerializeField]
		private AssetReferenceT<GameObject> _smokeVfx;

		[field: SerializeField]
		public IdentifiedProperty<CargoProductionWorkbenchRecipeDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public ILoadedContent[] Content { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> SmokeVfx { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
