using System;
using UnityEngine;

namespace UI.NumberSuffix
{
	[Serializable]
	public class NumberSuffixViewDescription
	{
		[Serializable]
		public class Threshold
		{
			[field: SerializeField]
			public long Value { get; private set; }

			[field: SerializeField]
			public bool NeedRemainder { get; private set; }

			[field: SerializeField]
			public string Suffix { get; private set; }
		}

		[field: SerializeField]
		public string LocaleCode { get; private set; }

		[field: SerializeField]
		public Threshold[] Thresholds { get; private set; }
	}
}
