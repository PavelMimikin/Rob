using System;
using Core;
using Framework.Core.Identified;
using UnityEngine;

namespace Game.Global.Settings
{
	[Serializable]
	public class WwiseSoundIdentifier : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<SoundLocalizationDescription> Identified { get; private set; }

		[field: SerializeField]
		public string WwiseIdentifier { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
