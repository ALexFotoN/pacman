using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Nastroika : MonoBehaviour
{
    [SerializeField] private Scrollbar _scrollBar;
    [SerializeField] private Scrollbar _scroolBarVoice;

    private void Start()
    {
        _scrollBar.value = PlayerPrefs.GetFloat("_Music", 1);
        _scroolBarVoice.value = PlayerPrefs.GetFloat("_Voice", 1);
    }

    public void ZvukIzmen()
    {
        PlayerPrefs.SetFloat("_Music", _scrollBar.value);
        PlayerPrefs.SetFloat("_Voice", _scroolBarVoice.value);
        PlayerPrefs.Save();
    }
}
