using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PartySelectionView : PartySelectionTutorialView
{
    List<List<Character>> characters;

    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.ActivateNextButton(false);

        if (!gameManager.isPvP)
            EnemyAction();

        characters = new List<List<Character>>();
        foreach (Player p in gameManager.players)
            characters.Add(new List<Character>());

        UIManager.OverrideNextButton(delegate
        {
            for (int i = 0; i < gameManager.players.Length; i++)
                if (gameManager.players[i].GetType() != typeof(EnemyAI))
                    for (int j = 0; j < characters[i].Count; j++)
                        gameManager.players[i].AddCharacter(new Model(characters[i][j], j));

            UIManager.ShowNext();
        });
    }
    protected override Character[] GetCharactersToShow(int playerIndex)
    {
        return gameManager.characterManager.GetFactionCharacters(gameManager.players[playerIndex].faction);
    }

    protected override Sprite GetSprite(int playerIndex, int spriteIndex)
    {
        return GetCharactersToShow(playerIndex)[spriteIndex].sprite;
    }

    protected override void ButtonAction(int playerIndex, Character character, GameObject player, PlayerPic pic)  
    {
        bool isAdding = player.GetComponent<Carousel>().HandleSelection(pic, true);
        CheckForNextScreen();

        if (isAdding) characters[playerIndex].Add(character); 
        else characters[playerIndex].Remove(character); 
    }

    void EnemyAction()
    {
        // TODO include faction enemies also

        GameObject enemy = Utility.Instance.CreateObject(playerModelsPrefab, container);

        for (int j = 0; j < gameManager.enemyManager.enemyList.Length; j++)
        {
            int b = j;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, enemy.GetComponent<Carousel>().contentArea).GetComponent<PlayerPic>();
            pic.Initialize(gameManager.enemyManager.enemyList[j].sprite, delegate
            {
                //? may be depreceated
                gameManager.players[1] = new EnemyAI(gameManager.enemyManager.enemyList[b]);
                enemy.GetComponent<Carousel>().HandleSelection(pic);
                CheckForNextScreen();
            });
        }    
    }
    protected override bool IsAmountOfActionTakenEnough(int actionCount)
    {
        return GetPlayerCount() + (gameManager.isPvP ? 0 : 1) == actionCount;
    }
}
