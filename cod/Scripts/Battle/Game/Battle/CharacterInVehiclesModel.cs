using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.Collections;

namespace Game.Battle
{
	public class CharacterInVehiclesModel
	{
		public enum CharacterVehiclesState
		{
			None = 0,
			InVehicle = 1,
			OutVehicle = 2,
			GotIntoVehicle = 3,
			GotOutVehicle = 4
		}

		public readonly Dictionary<int, HashSet<int>> VehicleCharacters;

		private readonly Dictionary<int, int> _characterVehicle;

		private readonly Dictionary<int, CharacterVehiclesState> _charactersVehicleState;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<int, int> _003CCharacterInVehicleIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<int> _003CVehicleVisible_003Ek__BackingField;

		public ReadOnlyDictionaryNonAlloc<int, int> CharacterInVehicleIds
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterInVehicleIds_003Ek__BackingField;
			}
		}

		public HashSet<int> VehicleVisible
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleVisible_003Ek__BackingField;
			}
		}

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
}
