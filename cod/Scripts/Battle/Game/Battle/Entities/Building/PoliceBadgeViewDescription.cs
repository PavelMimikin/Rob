using System;
using Core;
using Framework.Core.Identified;
using Models.References.Cop;
using UnityEngine;

namespace Game.Battle.Entities.Building
{
	[Serializable]
	public class PoliceBadgeViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<PoliceBadgeDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Sprite Icon { get; private set; }
	}
}
