using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PartySelectionView : PartySelectionTutorialView
{
    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.ActivateNextButton(false);

        if (!gameManager.isPvP)
            EnemyAction();
    }
    protected override Character[] GetCharactersToShow(int playerIndex)
    {
        return characterManager.GetFactionCharacters(gameManager.players[playerIndex].faction);
    }

    protected override Sprite GetSprite(int playerIndex, int spriteIndex)
    {
        return GetCharactersToShow(playerIndex)[spriteIndex].sprite;
    }

    protected override void ButtonAction(int playerIndex, Character character, GameObject player, PlayerPic pic)  
    {
        bool isAdding = player.GetComponent<Carousel>().HandleSelection(pic, true);
        CheckForNextScreen();

        if (isAdding) gameManager.players[playerIndex].AddCharacter(new Model(character));
        else gameManager.players[playerIndex].RemoveCharacter(new Model(character));
    }

    void EnemyAction()
    {
        // TODO include faction enemies also

        GameObject enemy = Utility.Instance.CreateObject(playerModelsPrefab, container);

        for (int j = 0; j < enemyManager.enemyList.Length; j++)
        {
            int b = j;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, enemy.GetComponent<Carousel>().contentArea).GetComponent<PlayerPic>();
            pic.Initialize(enemyManager.enemyList[j].sprite, delegate
            {
                //? may be depreceated
                enemyManager.SetEnemy(b);
                gameManager.players[1] = new EnemyAI(enemyManager.enemyList[b]);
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
