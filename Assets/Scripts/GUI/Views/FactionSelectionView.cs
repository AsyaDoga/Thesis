using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;
using static CharacterManager;

public class FactionSelectionView : CarouselView
{
    int factionsChosen;
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);

        for (int i = 0; i < GetPlayerCount(); i++)
        {
            GameObject player = Utility.Instance.CreateObject(playerModelsPrefab, container);
            Dictionary<Faction, Sprite> factions = characterManager.GetFactionsWithSprites();

            int a = i;
            foreach (KeyValuePair<Faction, Sprite> fact in factions)
            {
                PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, player.GetComponent<Carousel>().contentArea).GetComponent<PlayerPic>();
                pic.Initialize(fact.Value, delegate
                {
                    player.GetComponent<Carousel>().HandleSelection(pic);

                    gameManager.players[a].SetFaction(fact.Key);

                    CheckForNextScreen();
                });
            }
        }
    }
}
