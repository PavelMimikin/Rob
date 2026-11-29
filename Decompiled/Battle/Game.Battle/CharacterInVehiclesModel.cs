using System.Collections.Generic;
using Models.Utils.Collections;

namespace Game.Battle;

public class CharacterInVehiclesModel
{
	public enum CharacterVehiclesState
	{
		None,
		InVehicle,
		OutVehicle,
		GotIntoVehicle,
		GotOutVehicle
	}

	public readonly Dictionary<int, HashSet<int>> VehicleCharacters;

	private readonly Dictionary<int, int> _characterVehicle;

	private readonly Dictionary<int, CharacterVehiclesState> _charactersVehicleState;

	public ReadOnlyDictionaryNonAlloc<int, int> CharacterInVehicleIds { get; }

	public HashSet<int> VehicleVisible { get; }

	public void Clear()
	{
	}

	public CharacterVehiclesState GetCharactersVehicleState(int characterId)
	{
		return CharacterVehiclesState.None;
	}

	public void RemoveCharacterVehicleState(int characterId)
	{
	}

	public void AddCharacterInVehicleState(int characterId)
	{
	}

	public void AddCharacterOutVehicleState(int characterId)
	{
	}

	public void AddCharacterInVehicle(int characterId, int vehicleId)
	{
	}

	public void RemoveCharacter(int characterId)
	{
	}
}
