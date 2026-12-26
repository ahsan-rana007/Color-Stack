using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UiManager : MonoBehaviour
{
    public GameObject GamePanel;
    public GameObject WinPanel;
    public GameObject LossPanel;
    public TextMeshProUGUI levelnumber;
    public static UiManager Instance;
    public bool WinDone;
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
    }
    void Start()
    {
        GamePanel.SetActive(true);
        WinPanel.SetActive(false);
        LossPanel.SetActive(false);
        WinDone = false;
        levelnumber.text = "Level-" + PlayerPrefs.GetInt("level", 1).ToString();
        if (AdManager.instance)
        {
            AdManager.instance.showBannerAd();
            AdManager.instance.loadInterstitial();
        }
    }
    public void nextlevel()
    {
        if (PlayerPrefs.GetInt("level") >= (SceneManager.sceneCountInBuildSettings) - 1)
        {
            PlayerPrefs.SetInt("level", PlayerPrefs.GetInt("level", 1) + 1);
            int i = Random.Range(1, (SceneManager.sceneCountInBuildSettings));
            PlayerPrefs.SetInt("THISLEVEL", i);
            SceneManager.LoadScene(i);
        }
        else
        {
            PlayerPrefs.SetInt("level", SceneManager.GetActiveScene().buildIndex + 1);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
    public void restartlevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public IEnumerator WinDeclare()
    {
        if (!WinDone)
        {
            WinDone = true;
            if (Particaleffect.instance)
            {
                Particaleffect.instance.playpop();
            }
            if (AudioManager.instance)
            {
                AudioManager.instance.Play("Win");
            }
            Debug.Log("popo");
            yield return new WaitForSeconds(1f);
            GamePanel.SetActive(false);
            WinPanel.SetActive(true);
            if (AdManager.instance)
            {
                AdManager.instance.showInterstitial();
            }
        }
    }
}
