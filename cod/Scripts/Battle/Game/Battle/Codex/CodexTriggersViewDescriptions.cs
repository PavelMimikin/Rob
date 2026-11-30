using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.References;
using Models.References.Cargo;
using Models.References.Inventory;
using Models.References.VendorTree;
using UnityEngine;

namespace Game.Battle.Codex
{
	[HelpURL("https://confluence.i.kefir.games/pages/viewpage.action?pageId=189767597")]
	public class CodexTriggersViewDescriptions : ScriptableObject
	{
		[SerializeField]
		private List<CodexInventoryTriggerViewDescription> _newItemsTriggers;

		[SerializeField]
		private List<CodexCargoTriggerViewDescription> _cargosInHandsTriggers;

		[SerializeField]
		private List<CodexVendorTreeTriggerViewDescription> _vendorTreeNodesTriggers;

		private readonly Dictionary<string, CodexDescription> _codexByNewItems;

		private readonly Dictionary<string, CodexDescription> _codexByCargosInHands;

		[TupleElementNames(new string[] { "Node", "Codex" })]
		private readonly List<ValueTuple<VendorTreeNodeDescription, CodexDescription>> _vendorTreeNodeTriggersList;

		[TupleElementNames(new string[] { "Node", "Codex" })]
		[field: TupleElementNames(new string[] { "Node", "Codex" })]
		public ReadOnly.List<ValueTuple<VendorTreeNodeDescription, CodexDescription>> VendorTreeNodeTriggers
		{
			get; [param: TupleElementNames(new string[] { "Node", "Codex" })]
			private set;
		}

		public bool TryGetValue(InventoryItemDescription item, out CodexDescription codexDescription)
		{
			codexDescription = null;
			return false;
		}

		public bool TryGetValue(CargoDescription cargo, out CodexDescription codexDescription)
		{
			codexDescription = null;
			return false;
		}

		public void OnEnable()
		{
		}
	}
}
