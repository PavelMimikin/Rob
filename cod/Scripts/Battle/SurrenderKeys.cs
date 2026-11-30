using System;
using UnityEngine;
using UnityEngine.Localization;

[Serializable]
public class SurrenderKeys
{
	[field: SerializeField]
	public LocalizedString NoticeOfSurrender { get; private set; }

	[field: SerializeField]
	public LocalizedString SurrenderCooldown { get; private set; }
}
