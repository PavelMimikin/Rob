using System.Collections.Generic;
using Game.Locations;
using Models.References.HideObject;

namespace Game.Battle.HideObject
{
	public class HideObjectViewsDictionaryModel
	{
		public readonly IReadOnlyDictionary<LocationHideObjectDescription, LocationHideObjectView> HideObjectViewsDictionary;

		public HideObjectViewsDictionaryModel(LocationScreenViewModel locationScreenViewModel, BattleModel battleModel)
		{
		}
	}
}
