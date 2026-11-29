using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Mail;

[Serializable]
public struct MailCurrencyTooltipDescription
{
	[field: SerializeField]
	public LocalizedString Name { get; private set; }

	[field: SerializeField]
	public LocalizedString Description { get; private set; }
}
