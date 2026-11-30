using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Mail
{
	[Serializable]
	public struct MailCurrencyTooltipDescription
	{
		[field: SerializeField]
		public LocalizedString Name
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public LocalizedString Description
		{
			[IsReadOnly]
			get;
			private set; }
	}
}
