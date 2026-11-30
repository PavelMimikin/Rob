using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Models.References.Container;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Containers
{
	[Serializable]
	public class ContainerViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<ContainerDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public Switch WwiseSwitch { get; private set; }

		[field: SerializeField]
		public Event UnlockEvent { get; private set; }

		[field: SerializeField]
		public Event OpenAfterUnlockEvent { get; private set; }

		[field: SerializeField]
		public LocalizedString UnlockString { get; private set; }
	}
}
