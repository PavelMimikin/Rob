using System;
using System.Collections.Generic;
using Core;
using Models.References.Location;
using UnityEngine;

namespace Game.Global.UI
{
	public class UnknownNickNameRuleViewDescription : ScriptableObject
	{
		[Serializable]
		public class UnknownNickNameRuleVariant
		{
			[Flags]
			public enum MemberType
			{
				IsPartyMember = 1,
				IsClanMember = 2,
				Other = 4
			}

			[Tooltip("Отображать никнейм неизвестным на этой локации")]
			[field: SerializeField]
			public IdentifiedProperty<LocationDescription> LocationDescription { get; set; }

			[Tooltip("Отображать никнейм неизвестным если")]
			[field: SerializeField]
			public MemberType UnknownNickNameCondition { get; set; }
		}

		[SerializeField]
		private UnknownNickNameRuleVariant[] _locationVariants;

		private Dictionary<string, UnknownNickNameRuleVariant.MemberType> _variantsMap;

		private void InitMap()
		{
		}

		public string GetNickNameByRule(string nickName, bool isPartyMember, bool isClanMember, LocationDescription locationDescription, string unknownNickName, out bool isUnknownNickName)
		{
			isUnknownNickName = default(bool);
			return null;
		}
	}
}
