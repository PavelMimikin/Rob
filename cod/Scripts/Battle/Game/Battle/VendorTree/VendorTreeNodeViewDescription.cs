using System;
using Core;
using Framework.Core.Identified;
using Kefir.InspectorAttributes;
using Models.References.VendorTree;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	[Serializable]
	public class VendorTreeNodeViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<VendorTreeNodeDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public int Priority { get; set; }

		[field: SerializeField]
		[field: TooltipIcon("Местоположение ноды в координатной плоскости. Используется только у корневой ноды.", null)]
		public VendorTreeQuadrant Quadrant { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Позиция контейнера дочерних нод относительно родительской ноды", null)]
		public int ChildrenSlideX { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Позиция текущей ноды относительно родительской ноды", null)]
		public int SelfSlideX { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Позиция текущей ноды относительно родительской ноды", null)]
		public int SelfSlideY { get; private set; }

		[field: SerializeField]
		public EnumViewDescriptionsProperty<VendorTreeCustomNodeEnumViewDescriptions> CustomParent { get; private set; }
	}
}
