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

            if (panicked)
            {
                if (!gameManager.isReacting) // next step is movement
                {
                    infoText.text = "Perform an entire run towards the nearest edge.";
                    Destroy(rde.gameObject);
                    ResolutionQuestionElement rqe = Utility.Instance.CreateObject(questionElementPrefab, container).GetComponent<ResolutionQuestionElement>();
                    rqe.Initialize("Is the model out of the map?", delegate
                    { // yes
                        Destroy(rqe.gameObject);
                        GetCurrentPlayer().GetActiveModel().SetState(Model.State.DEAD);
                        infoText.text = GetCurrentPlayer().GetActiveModel().character.name + " died.";
                        UIManager.ActivateNextButton(true);
                        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPReactionView>()));
                    }, delegate
                    { // no
                        Destroy(rqe.gameObject);
                        UIManager.Show(UIManager.GetView<TPReactionView>());
                    });
                }
                else // reaction
                {
                    Destroy(rde.gameObject);
                    infoText.text = "You are panicked. \nYou can only Dodge towards the edge of the field.";
                    UIManager.ActivateNextButton(true);
                    UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPReactionView2>()));
                }
            }
            else
            {
                infoText.text = "Succesful roll!";
                Utility.Instance.DoActionAfter(1f, () => UIManager.Show(gameManager.isReacting ?
                                                        UIManager.GetView<TPReactionView>():
                                                        UIManager.GetView<TPMovementView>()));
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
        return gameManager.isReacting ? gameManager.players[GetReactivePlayerIndex()] : gameManager.players[GetActivePlayerIndex()];
    }
}
