using System;
using ColorTheme;
using Core;
using Framework.Core.Identified;
using Game.Global.Clan.ClanDialog;
using Models.References.Clan;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Clan
{
	[Serializable]
	public class ClanLogTypeViewDescription : IIdentified
	{
		[SerializeField]
		public PaletteColor _color;

		[field: SerializeField]
		public IdentifiedProperty<ClanLogTypeDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Title { get; private set; }

		[field: SerializeField]
		public LocalizedString Localize { get; private set; }

		[field: SerializeField]
		public ClanTabs AvailableOnTabs { get; private set; }

		public Color Color
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}
	}
}
