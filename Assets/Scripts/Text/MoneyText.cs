using System.Collections;
using TMPro;
using UnityEngine;

public class MoneyText : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private AudioClip soundMoney;

    private int maxPartsCount = 10;
    private int partsCount;
    private float period = 0.1f;
    private int previousMoney = 0;

    public void StartCounter()
    {
        partsCount = maxPartsCount;
        SoundManager.Instance.Play(soundMoney, AudioType.SFX);
        StartCoroutine(Counter());
    }

    private IEnumerator Counter()
    {
        while (text.text != MoneyManager.Bank.ToString())
        {
            int currentMoney = previousMoney + (MoneyManager.Bank - previousMoney) / partsCount;
            partsCount--;
            text.text = currentMoney.ToString();
            yield return new WaitForSeconds(period);
        }
        previousMoney = MoneyManager.Bank;
    }
}