using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Dice: MonoBehaviour
{
    [SerializeField] public Sprite[] diceFaces;
    [SerializeField] public Sprite[] diceRandoms;
    [SerializeField] public Button button;

    public Image image;
    public float duration;
    public float changeSpeed;

    private int result;
    private System.Action afterAction;

    public void Initialize(bool isEnemy, System.Action action = null)
    {
        result = -1;
        image.sprite = diceRandoms[Random.Range(0, diceRandoms.Length - 1)];

        button.onClick.RemoveAllListeners();
        if (!isEnemy)
            button.onClick.AddListener(delegate
            {
                RollDice();
                button.onClick.RemoveAllListeners();
            });
        else
        {
            RollDice();
        }
        afterAction = action;
    }
    public bool IsRolled()
    {
        return result > 0;
    }
    public int GetResult()
    {
        return result;
    }
    void RollDice()
    {
        int result = Random.Range(1,7);
        RollDiceAnim(result);
    }

    void RollDiceAnim(int result)
    {
        StartCoroutine(RollDiceAnimCo(result));
    }
    IEnumerator RollDiceAnimCo(int result)
    {
        float startTime = duration;
        
        while (startTime > 0)
        {
            image.sprite = diceRandoms[Random.Range(0, diceRandoms.Length - 1)];
            startTime -= changeSpeed;
            yield return new WaitForSeconds(changeSpeed);
        }

        image.sprite = diceFaces[result - 1];

        yield return new WaitForSeconds(1.5f);
        this.result = result;
        if (afterAction != null) afterAction();
    }

}