using System.Collections.Generic;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Models.Models;

namespace Game.Start.ReferencesProvider
{
	public interface IReferencesProvider
	{
		IAwaiter<IEither<StartGameError, References>> Provide(List<string> referencesUrls, string referencesHash);
	}
}
