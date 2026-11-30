using System;
using Core;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Builder
{
	[Serializable]
	public class BuilderGroupViewDescription : EnumViewDescription
	{
		[field: SerializeField]
		public LocalizedString Title { get; private set; }
	}
}
