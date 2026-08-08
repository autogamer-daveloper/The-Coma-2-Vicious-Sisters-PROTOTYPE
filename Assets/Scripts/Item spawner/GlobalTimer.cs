using UnityEngine;
using System.Collections;

public class GlobalTimer : MonoBehaviour
{
    [Header("__ Timers __")]
    [SerializeField] private TimerPart[] timer;

    private void Start()
    {
        for (int i = 0; i < timer.Length; i++)
        {
            int index = i;
            StartCoroutine(StartCountTime(index, timer[index].delay));
        }
    }

    IEnumerator StartCountTime(int timeId, float delay)
    {
        yield return new WaitForSeconds(delay);
        timer[timeId].counted += 1;
        StartCoroutine(StartCountTime(timeId, delay));
    }

    internal int GetNumberFromGlobalTimer(int id)
    {
        return timer[id].counted;
    }
}

[System.Serializable]
internal class TimerPart
{
    public float delay = 12.5f;
    public int counted = 0;
}