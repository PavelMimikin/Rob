using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Models.References.Door;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle
{
	[Serializable]
	public class DoorViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<DoorDescription> Identified { get; private set; }

		[field: SerializeField]
		public bool HasGlass { get; private set; }

		[field: SerializeField]
		public Event BreakSound { get; private set; }

		[field: SerializeField]
		public LocalizedString NameString { get; private set; }

		[field: SerializeField]
		public LocalizedString OpenActionHint { get; private set; }

		[field: SerializeField]
		public LocalizedString CloseActionHint { get; private set; }

		[field: SerializeField]
		public AnimationCurve OpenAnimationCurve { get; private set; }

		[field: SerializeField]
		public AnimationCurve CloseAnimationCurve { get; private set; }

		[field: SerializeField]
		public Switch WwiseSwitch { get; private set; }

		[field: SerializeField]
		public Event Open { get; private set; }

		[field: SerializeField]
		public Event Close { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
