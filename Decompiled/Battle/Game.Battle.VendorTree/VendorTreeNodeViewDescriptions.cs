using System;
using System.Runtime.CompilerServices;
using Core;
using Kefir.InspectorAttributes;
using Models.Models.Realm;
using Models.References.VendorTree;
using UnityEngine;

namespace Game.Battle.VendorTree;

public class VendorTreeNodeViewDescriptions : ViewDescriptions<VendorTreeNodeDescription, VendorTreeNodeViewDescription>
{
	[SerializeField]
	private int _realmVersion;

	[CompilerGenerated]
	private Action m_BecomeDirty;

	public RealmVersion RealmVersion => default;

	[field: SerializeField]
	[field: TooltipIcon("Начальное расстояние между нодами", null)]
	public int StartCoordsX { get; private set; }

	public event Action BecomeDirty
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	protected override void AfterDeserialize()
	{
	}
}
