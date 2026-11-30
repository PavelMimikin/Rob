namespace Game.Battle.Entities.Player.Talks
{
	public enum PrintPhraseState : byte
	{
		None = 0,
		Start = 1,
		Printing = 2,
		ShowFull = 3,
		ShowFullNoDelay = 4,
		DelayVariants = 5
	}
}
