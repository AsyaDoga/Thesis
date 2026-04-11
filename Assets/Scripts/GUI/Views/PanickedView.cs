using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PanickedView : ViewWithPic
{
    [SerializeField] GameObject diceElementPrefab;
    [SerializeField] GameObject questionElementPrefab;
    [SerializeField] TextMeshProUGUI infoText;
    [SerializeField] Transform container;
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);
        UIManager.ActivateBackButton(false);

        infoText.text = "You are in a panicked state.\nPerform a morale roll.";

        ResolutionDiceElement rde = Utility.Instance.CreateObject(diceElementPrefab, container).GetComponent<ResolutionDiceElement>();
        rde.Initialize(GetCurrentPlayer().GetActiveModel().character.sprite, 1, delegate
        {
            bool panicked = rde.GetDice()[0].GetResult() <= GetCurrentPlayer().GetActiveModel().character.Morale;
            Debug.Log(panicked);

            if (panicked)
            {
                if (!gameManager.isReacting) // next step is movement
                {
                    infoText.text = "Perform an entire run towards the nearest edge.";
                    ResolutionQuestionElement rqe = Utility.Instance.CreateObject(questionElementPrefab, container).GetComponent<ResolutionQuestionElement>();
                    rqe.Initialize("Is the model out of the map?", delegate
                    { // yes
                        GetCurrentPlayer().GetActiveModel().SetState(Model.State.DEAD);
                        infoText.text = GetCurrentPlayer().GetActiveModel().character.name + " died.";
                        UIManager.ActivateNextButton(true);
                        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPReactionView>()));
                    }, delegate
                    { // no
                        UIManager.Show(UIManager.GetView<TPReactionView>());
                    });
                }
            }
            else
            {
                infoText.text = "Succesful roll!";
                UIManager.Show(UIManager.GetView<TPMovementView>());
            }
        }, gameManager.IsCurrentPlayerEnemy());
    }

    public override void DoHide()
    {
        base.DoHide();

        Utility.Instance.CleanUp(container);
    }
    protected override Player GetCurrentPlayer()
    {
        return gameManager.players[GetActivePlayerIndex()];
    }
}
