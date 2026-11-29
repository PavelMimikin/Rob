namespace Game.Global.Party;

public class InviteToPartyIntentionModel
{
	private const long Empty = -1L;

	public bool HaveIntention => false;

	public long PublicId { get; set; }

	public void Clear()
	{
	}
}
