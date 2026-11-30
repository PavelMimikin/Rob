using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Realm.Map.InfoPanel
{
	public class RealmInfoDescriptionView : RealmInfoModuleView
	{
		[SerializeField]
		private LocalizeStringEvent _description;

		public void SetDescription(LocalizedString description)
		{
		}
	}
}
