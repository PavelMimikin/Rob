using System;
using UI;
using UnityEngine;

namespace Game.Global.EpicOnlineServices
{
	[Serializable]
	public class EosLocalization
	{
		[field: SerializeField]
		public Text InitializationError { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly AuthorizationError { get; private set; }
	}
}
