using System;
using Core;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	[Serializable]
	public class VendorTreeCustomNode
	{
		[field: SerializeField]
		public EnumViewDescriptionsProperty<VendorTreeCustomNodeEnumViewDescriptions> Identified { get; private set; }

		[field: SerializeField]
		public RectTransform ChildrenContainer { get; private set; }
	}
}
