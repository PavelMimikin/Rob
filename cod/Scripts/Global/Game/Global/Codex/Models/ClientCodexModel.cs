using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Models.Data;
using Models.Models.Codex;
using Models.References;

namespace Game.Global.Codex.Models
{
	public class ClientCodexModel
	{
		[TupleElementNames(new string[] { "Codex", "Action", "ForceHide" })]
		private readonly Queue<ValueTuple<CodexDescription, Action, bool>> _queue;

		private readonly CodexModel _serverModel;

		public bool HasActiveModal { get; set; }

		public int UnlockedHintsCount { get; set; }

		public int ViewedHintsCount { get; set; }

		public CodexEntryData this[CodexDescription codex]
		{
			get
			{
				return null;
			}
		}

		public ClientCodexModel(CodexModel serverModel)
		{
		}

		public bool TryEnqueueHint(CodexDescription codex, Action action = null, bool forceHide = false)
		{
			return false;
		}

		public bool TryDequeueHint(out CodexDescription codex, [CanBeNull] out Action action, out bool forceHide)
		{
			codex = null;
			action = null;
			forceHide = default(bool);
			return false;
		}
	}
}
