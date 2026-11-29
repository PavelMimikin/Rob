using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Models.Data;
using Models.Models.Codex;
using Models.References;

namespace Game.Global.Codex.Models;

public class ClientCodexModel
{
	private readonly Queue<(CodexDescription Codex, Action Action, bool ForceHide)> _queue;

	private readonly CodexModel _serverModel;

	public bool HasActiveModal { get; set; }

	public int UnlockedHintsCount { get; set; }

	public int ViewedHintsCount { get; set; }

	public CodexEntryData this[CodexDescription codex] => null;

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
		forceHide = default;
		return false;
	}
}
