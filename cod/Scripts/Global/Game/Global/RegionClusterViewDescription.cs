using System;
using System.Collections.Generic;
using Core;
using Framework.Core.Identified;
using Models.References;
using UnityEngine;

namespace Game.Global
{
	[Serializable]
	public class RegionClusterViewDescription : IIdentified
	{
		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public IdentifiedProperty<RegionClusterDescription> Identified { get; private set; }

		[field: SerializeField]
		public List<string> Countries { get; private set; }
	}
}
