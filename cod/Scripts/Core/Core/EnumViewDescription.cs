using System;
using Framework.Core.Identified;
using UnityEngine;

namespace Core
{
	[Serializable]
	public class EnumViewDescription : IIdentified
	{
		[field: SerializeField]
		public string Id { get; private set; }

		[field: SerializeField]
		[field: HideInInspector]
		public string Guid { get; private set; }
	}
}
