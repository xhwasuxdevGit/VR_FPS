using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class WaveText : MonoBehaviour
{
    [SerializeField] private WaveManager _waveManager;
    [SerializeField] private WaveDataSO _waveData;
    [SerializeField] private TMP_Text _text;

    private void OnEnable()
    {
        BindEvents();
    }

    private void OnDisable()
    {
        UnBindEvents();
    }

    private void BindEvents()
    {
        _waveManager.BreakTimeStart += Show;
    }

    private void UnBindEvents()
    {
        _waveManager.BreakTimeStart -= Show;
    }

    private void Show(int waveNumber)
    {
        StopAllCoroutines();
        StartCoroutine(ShowForDuration(waveNumber));
    }

    private IEnumerator ShowForDuration(int waveNumber)
    {
        _text.text = $"WAVE {waveNumber}";
        _text.gameObject.SetActive(true);
        yield return new WaitForSeconds(_waveData.TextMarkTime);
        _text.gameObject.SetActive(false);
    }
}
