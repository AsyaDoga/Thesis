using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPhaseView : AView
{
    [SerializeField] TextMeshProUGUI text;
    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateBackButton(false);
        text.text = "Discard any unspent activation tokens.";

        foreach (Player p in gameManager.players)
            p.ResetRound();

        gameManager.activePlayerIndex = gameManager.activePlayerIndex == 0 ? 1 : 0;

        UIManager.CleanUp();

        int i = 0;
        foreach (Player p in gameManager.players)
            if (p.IsOutOfGame())
            {
                text.text = (p.GetType() == typeof(EnemyAI) ? p.GetLeader().character.name : "Player " + (i + 1)) + " lost the game.";
                i++;
                UIManager.OverrideNextButton(() => SceneManager.LoadScene(0));          
                return;
            }

        if (!gameManager.isPvP && gameManager.IsCurrentPlayerEnemy())
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<UpkeepPhaseView>()));
        else
            UIManager.OverrideNextButton(() => UIManager.Show(UIManager.GetView<StrategicPhaseView>()));
    }
}
