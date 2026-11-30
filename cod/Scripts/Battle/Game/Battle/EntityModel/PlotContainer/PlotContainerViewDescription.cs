using System;
using Core;
using Framework.Core.Identified;
using Models.References.PlotContainers;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.PlotContainer
{
	[Serializable]
	public class PlotContainerViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<PlotContainerDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Name { get; private set; }
	}
}
