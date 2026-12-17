using System.Collections.Generic;
using UnityEngine;

public class GameSystemManager : MonoBehaviour
{
    [SerializeField] private BattleUIManager battleUIManager;

    [SerializeField]
    private List<CharacterMain> initialCharacters = new();

    private readonly List<CharacterMain> characters = new();

    private void Start()
    {
        foreach (CharacterMain character in initialCharacters)
        {
            RegisterCharacter(character);
        }
    }

    public void RegisterCharacter(CharacterMain character)
    {
        if (character == null || characters.Contains(character))
            return;

        characters.Add(character);

        character.OnDied += HandleCharacterDied;

        battleUIManager.RegisterCharacter(character);
    }

    private void HandleCharacterDied(CharacterMain deadCharacter)
    {
        deadCharacter.OnDied -= HandleCharacterDied;

        characters.Remove(deadCharacter);

        battleUIManager.UnregisterCharacter(deadCharacter);

        Debug.Log($"{deadCharacter.name} 사망 처리 완료");
        CheckBattleEnd();
    }


    private void CheckBattleEnd()
    {
        bool playerAlive = false;
        bool enemyAlive = false;

        foreach (CharacterMain character in characters)
        {
            if (character.GetTeam() == Team.Player)
                playerAlive = true;

            if (character.GetTeam() == Team.Enemy)
                enemyAlive = true;
        }

        // TODO 1: 적이 모두 죽었다면 승리
        if(!enemyAlive && !playerAlive)
        {
            Debug.Log("무승부");
        }
        else if(!enemyAlive)
        {
            Debug.Log("승리");;
        }
        else if(!playerAlive)
        {
            Debug.Log("패배");
        }
        // TODO 2: 아군이 모두 죽었다면 패배

        // TODO 3: 양쪽 모두 전멸했다면 무승부
    }
}