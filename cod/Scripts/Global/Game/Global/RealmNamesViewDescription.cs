using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global
{
	public class RealmNamesViewDescription : ScriptableObject
	{
		[SerializeField]
		private List<LocalizedString> _firstNameCollection;

		[SerializeField]
		private List<LocalizedString> _secondNameCollection;

		public void GetNamesByIndex(int i, int j, out LocalizedString name1st, out LocalizedString name2nd)
		{
			name1st = null;
			name2nd = null;
		}
	}
}
