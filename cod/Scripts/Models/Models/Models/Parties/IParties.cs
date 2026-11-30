using System.Collections;
using System.Collections.Generic;
using Models.Models.Party;

namespace Models.Models.Parties
{
	public interface IParties : IEnumerable<PartyModel>, IEnumerable
	{
		void AddParty(PartyModel partyModel);

		void RemoveParty(string partyId);

		void AddToParty(int entityId, string partyId);

		void RemoveFromParty(int entityId);

		bool TryGetParty(string partyId, out PartyModel partyModel);

		bool TryGetPartyByEntity(int entityId, out PartyModel partyModel);
	}
}
