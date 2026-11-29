namespace Game.Battle.Entities.Player.Talks;

public enum PrintPhraseState : byte
{
	None,
	Start,
	Printing,
	ShowFull,
	ShowFullNoDelay,
	DelayVariants
}
