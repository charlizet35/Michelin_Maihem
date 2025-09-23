using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private Image uiFill;
    public int Duration;
    private int remainingDuration;

    private void Start()
    {
        Begin(Duration);
    }

    private void Begin(int Second)
    {
        remainingDuration = Second;
        StartCoroutine(UpdateTimer());
    }

    private IEnumerator UpdateTimer()
    {
        while (remainingDuration >= 0)
        {

            uiFill.fillAmount = Mathf.Clamp01((float)remainingDuration / (float)Duration);


            yield return new WaitForSeconds(1f);


            remainingDuration--;
        }


        OnTimerComplete();
    }

    private void OnTimerComplete()
    {
        Debug.Log("Timer Complete!");
    }
}