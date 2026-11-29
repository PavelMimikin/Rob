using System.Collections.Generic;
using TalkSystem.TalkSystem.Runtime;
using TalkSystem.TalkSystem.Runtime.Contexts;

namespace Game.Battle.Entities.Player.Talks;

internal class TalkInternalModel
{
	private readonly Stack<RuntimeNode> _stack;

	public HashSet<RuntimeNode> Added { get; }

	public NpcContextNode Npc { get; set; }

	public List<RuntimeNode> Variants { get; }

	public bool HasCloseIntention { get; set; }

	public bool Updated { get; set; }

	public int Select { get; set; }

	public NpcPhrase NpcPhrase { get; private set; }

	public PrintPhraseState PrintState { get; set; }

	public int Symbols { get; set; }

	public void MoveTo(RuntimeNode node)
	{
	}

	public void MoveToBack()
	{
	}

	public void SetPhrase(NpcPhrase phrase)
	{
	}
}
