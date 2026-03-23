using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpkeepPhaseView : AView
{
    [SerializeField] Transform container;
    [SerializeField] GameObject playerUI;
    [SerializeField] GameObject modelUI;
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        for (int i = 0; i < gameManager.players.Length; i++)
        {
            Carousel playerGUI = Utility.Instance.CreateObject(playerUI, container).GetComponent<Carousel>();
            playerGUI.SetText("Player " + (i + 1));

            List<Model> party = gameManager.players[i].party;
            foreach (Model model in party)
            {
                UpkeepPhasePlayer upp = Utility.Instance.CreateObject(modelUI, playerGUI.contentArea).GetComponent<UpkeepPhasePlayer>();
                model.ResetActivationPoints();
                upp.Initialize(model.character.sprite, model.currentActivationPoints);
            }           
        }

        UIManager.OverrideNextButton(() => 
        UIManager.Show(gameManager.IsCurrentPlayerEnemy() ? UIManager.GetView<TPReactionView>() :
                                                            UIManager.GetView<TPActivationView>(), false, true));
    }

    public override void DoHide()
    {
        base.DoHide();

        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }
}
