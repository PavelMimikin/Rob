using System;
using Core;
using Framework.Core.Identified;
using Game.Battle.Entities.Cargo;
using Models.References.Cargo;
using UnityEngine;

namespace Game.Battle
{
	[Serializable]
	public class CargoViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CargoDescription> Identified { get; private set; }

		[field: SerializeField]
		public CargoViewConfiguration View { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
