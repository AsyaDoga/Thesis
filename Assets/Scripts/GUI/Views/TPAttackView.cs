using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView : AView
{
    [SerializeField] PlayerPic reactivePlayer;
    [SerializeField] Transform continerPlayer;
    [SerializeField] GameObject playerPicPrefab;

    [SerializeField] Button meleeBtn;
    [SerializeField] Button rangedAttackBtn;
    [SerializeField] Button yesBtn;
    [SerializeField] Button noBtn;

    [SerializeField] GameObject[] views;

    public override void Initialize()
    {
        for (int i = 0; i < views.Length; i++) { views[i].SetActive(i == 0); }

        meleeBtn.onClick.RemoveAllListeners();
        meleeBtn.onClick.AddListener(() => Show(2));

        rangedAttackBtn.onClick.RemoveAllListeners();
        rangedAttackBtn.onClick.AddListener(() => Show(3));

        yesBtn.onClick.RemoveAllListeners();
        yesBtn.onClick.AddListener(() => Show(3));

        noBtn.onClick.RemoveAllListeners();
        noBtn.onClick.AddListener(() => Show(1));
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);

        reactivePlayer.Initialize(characterManager.GetPartyLeader(gameManager.activePlayerIndex).sprite);

        Character[] playerCharacters = characterManager.GetParty(gameManager.activePlayerIndex);

        for (int i = 0; i < playerCharacters.Length; i++)
        {
            int a = i;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(gameManager.activePlayerIndex)[i].sprite, delegate
            {
                Show(1);
            });
        }
    }

    void Show(int viewNo)
    {
        for (int i = 0; i < views.Length; i++) { views[i].SetActive(i == viewNo); }
    }
}
