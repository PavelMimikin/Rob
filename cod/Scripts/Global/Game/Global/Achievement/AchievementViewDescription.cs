using System;
using Core;
using Framework.Core.Identified;
using Models.References.Achievement;
using UI;
using UnityEngine;

namespace Game.Global.Achievement
{
	[Serializable]
	public class AchievementViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<AchievementDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Text Name { get; private set; }

		[field: SerializeField]
		public Text<int> Description { get; private set; }
	}
}
