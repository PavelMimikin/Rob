using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.LightProbesManager
{
	public class CompositeSharedMaterialsProvider : ISharedMaterialsProvider
	{
		private Action _materialsUpdated;

		private static readonly List<Material> _materials;

		private readonly HashSet<ISharedMaterialsProvider> _registeredProviders;

		event Action ISharedMaterialsProvider.MaterialsUpdated
		{
			add
			{
			}
			remove
			{
			}
		}

		public void Notify()
		{
		}

		public void Subscribe(ISharedMaterialsProvider sharedMaterialsProvider)
		{
		}

		public void Unsubscribe(ISharedMaterialsProvider sharedMaterialsProvider)
		{
		}

		List<Material> ISharedMaterialsProvider.GetMaterials()
		{
			return null;
		}
	}
}
