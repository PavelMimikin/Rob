using System;
using Framework.Core.Identified;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global
{
	[Serializable]
	public class LocationNameViewDescription : IIdentified
	{
		[SerializeField]
		private string _id;

		[field: SerializeField]
		public Text Name { get; private set; }

		[field: SerializeField]
		public LocalizedString ShortName { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public LocalizedString Subtitle { get; private set; }

		[field: Header("Global Map")]
		[field: SerializeField]
		public Sprite RealmLocationIcon { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
