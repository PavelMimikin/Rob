using System.Collections;
using System.Collections.Generic;
using Models.Models.Party;

namespace Models.Models.Parties
{
	public class Parties : IParties, IEnumerable<PartyModel>, IEnumerable
	{
		private readonly Dictionary<string, PartyModel> _parties;

		private readonly Dictionary<int, PartyModel> _partiesByEntity;

		public void AddParty(PartyModel partyModel)
		{
		}

		public void RemoveParty(string partyId)
		{
		}

		public void AddToParty(int entityId, string partyId)
		{
		}

		public void RemoveFromParty(int entityId)
		{
		}

		public bool TryGetParty(string partyId, out PartyModel partyModel)
		{
			partyModel = null;
			return false;
		}

		public bool TryGetPartyByEntity(int entityId, out PartyModel partyModel)
		{
			partyModel = null;
			return false;
		}

		public IEnumerator<PartyModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
