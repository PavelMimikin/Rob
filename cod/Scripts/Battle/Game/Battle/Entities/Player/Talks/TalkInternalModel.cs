using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TalkSystem.TalkSystem.Runtime;
using TalkSystem.TalkSystem.Runtime.Contexts;

namespace Game.Battle.Entities.Player.Talks
{
	internal class TalkInternalModel
	{
		private readonly Stack<RuntimeNode> _stack;

		[CompilerGenerated]
		private readonly HashSet<RuntimeNode> _003CAdded_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<RuntimeNode> _003CVariants_003Ek__BackingField;

		public HashSet<RuntimeNode> Added
		{
			[CompilerGenerated]
			get
			{
				return _003CAdded_003Ek__BackingField;
			}
		}

		public NpcContextNode Npc { get; set; }

		public List<RuntimeNode> Variants
		{
			[CompilerGenerated]
			get
			{
				return _003CVariants_003Ek__BackingField;
			}
		}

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
}
