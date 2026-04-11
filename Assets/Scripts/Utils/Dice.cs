using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dice: MonoBehaviour
{
    [SerializeField] Sprite[] diceFaces;
    [SerializeField] Sprite[] diceRandoms;
    [SerializeField] Button button;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] GameObject tick;

    public Image image;
    public float duration;
    public float changeSpeed;

    protected int result;
    protected bool isRolled;
    protected System.Action afterAction;

    public void Initialize(bool isAuto, System.Action action = null)
    {
        result = RollDice();
        image.sprite = diceRandoms[Random.Range(0, diceRandoms.Length - 1)];
        tick.SetActive(false);

        button.onClick.RemoveAllListeners();
        if (!isAuto)
            button.onClick.AddListener(delegate
            {
                RollDiceAnim(result);
                button.onClick.RemoveAllListeners();
            });
        else
        {
            RollDiceAnim(result);
        }
        afterAction = action;
    }
    public bool IsRolled()
    {
        return isRolled;
    }
    public int GetResult()
    {
        return 17;
        //return result;
    }

    protected virtual int GetMax()
    {
        return 6;
    }

    int RollDice()
    {
        return (int)Random.Range(1, GetMax() + 1); 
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
        tick.SetActive(true);

        yield return new WaitForSeconds(1.5f);
        this.result = result;
        isRolled = true;
        
        if (afterAction != null) afterAction();
    }

}