using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPReactionView : TacticalPhaseView
{
    [Header ("Buttons")]
    [SerializeField] Button assistButton;
    [SerializeField] Button attackButton;
    [SerializeField] Button dodgeButton;

    [Header("Views")]
    [SerializeField] GameObject beforeView;
    [SerializeField] GameObject afterView;
    public override void Initialize()
    {
        beforeView.SetActive(true);
        afterView.SetActive(false);

        assistButton.onClick.RemoveAllListeners();
        assistButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAssistView>(), false, true));

        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView>(), false, true));

        dodgeButton.onClick.RemoveAllListeners();
        dodgeButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDodgeView>(), false, true));
    }

    // TODO HANDLE NEXT button
    /*public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(true);

        int reactivePlayerIndex = gameManager.activePlayerIndex == 0 ? 1 : 0;
        currentPlayer.Initialize(characterManager.GetPartyLeader(reactivePlayerIndex).sprite);

        Character[] playerCharacters = characterManager.GetParty(reactivePlayerIndex);

        for (int i = 0; i < playerCharacters.Length; i++)
        {
            int a = i;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(reactivePlayerIndex)[i].sprite, delegate
            {
               
                beforeView.SetActive(false);
                afterView.SetActive(true);
            });
        }
    }*/

    protected override int GetCurrentPlayerIndex()
    {
        return GetReactivePlayerIndex();
    }
    protected override int GetShownPlayerIndex()
    {
        return GetCurrentPlayerIndex();
    }
    protected override void ButtonAction(PlayerPic pic, int index)
    {
        base.ButtonAction(pic, index);

        // TODO handle more than 1 character selection and save them
        beforeView.SetActive(false);
        afterView.SetActive(true);
    }
}
