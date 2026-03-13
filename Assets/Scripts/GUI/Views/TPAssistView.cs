using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPAssistView : AView
{
    [SerializeField] PlayerPic reactivePlayer;
    [SerializeField] Transform continerPlayer;
    [SerializeField] GameObject playerPicPrefab;

    public override void Initialize()
    {
    }

    // TODO exclude current chosen model as reactive
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);

        int reactivePlayerIndex = gameManager.activePlayerIndex == 0 ? 1 : 0;

        reactivePlayer.Initialize(characterManager.GetPartyLeader(reactivePlayerIndex).sprite);

        Character[] playerCharacters = characterManager.GetParty(reactivePlayerIndex);

        for (int i = 0; i < playerCharacters.Length; i++)
        {
            int a = i;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(reactivePlayerIndex)[i].sprite, delegate
            {
                UIManager.Show(UIManager.GetView<TPActionView>(), false, true);
            });
        }
    }
}
