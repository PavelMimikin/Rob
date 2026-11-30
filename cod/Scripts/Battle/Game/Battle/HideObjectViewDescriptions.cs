using Core;
using Models.References.HideObject;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle
{
	public class HideObjectViewDescriptions : ViewDescriptions<HideObjectDescription, HideObjectViewDescription>
	{
		[field: SerializeField]
		public LocalizedString SearchString { get; private set; }

		[field: SerializeField]
		public LocalizedString HideString { get; private set; }
	}
}
