
using TMPro;
using UnityEngine;

public class TPChooseClosestView : TacticalPhaseView
{
    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        EnemyAI enemy = (EnemyAI)gameManager.players[GetCurrentPlayerIndex()];
        string enemyName = enemy.GetActiveModel().character.name;
        switch(enemy.movement)
        {
            case Player.PlayerMovement.Idle:
                break;
            case Player.PlayerMovement.BaseContact:
                playerModels.text.text = enemyName + " walks into a base contact with the closest model.\n Choose below.";
                break;
            case Player.PlayerMovement.RunTowards:
                string target = "";
                switch (((Enemy)enemy.GetActiveModel().character).targetPriorityActive)
                {
                    case Enemy.Target.LowestHP:
                        target = "with the lowest HP";
                        break;
                    case Enemy.Target.Closest:
                        target = "that is the closest";
                        break;
                    case Enemy.Target.Activated:
                        target = "activated";
                        break;
                }
                playerModels.text.text = enemyName + " runs towards the model " + target + " that \nsatisfies the conditions.\n Choose below.";
                break;
            case Player.PlayerMovement.RunTowardsClosest:
                playerModels.text.text = enemyName + " runs towards the closest model.\n Choose below.";
                break;
        }
    }
    protected override int GetCurrentPlayerIndex()
    {
        return GetActivePlayerIndex();
    }

    protected override int GetShownPlayerIndex()
    {
        return GetReactivePlayerIndex();
    }
    protected override void ButtonAction(PlayerPic pic, int index)
    {
        base.ButtonAction(pic, index);

        UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<TPReactionView>(), false, true));

        playerModels.HandleSelection(pic);
        CheckForNextScreen();

        gameManager.players[GetCurrentPlayerIndex()].SetRelatedCharacter(index);
        gameManager.players[GetCurrentPlayerIndex()].SetAction(Player.PlayerAction.Attack);
    }

}
