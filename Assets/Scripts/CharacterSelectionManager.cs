
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;

public class CharacterSelectionManager : MonoBehaviour
{


    public Image characterFoto;
    public TMP_Text characterNombre;
    public Sprite[] characterSprites;
    public AudioClip[] narratorClip;
    public AudioSource narrator;
    public string[] characterNames;
    public GameObject characterSelectPanel;
    public GameObject stageSelectPanel;
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public AudioMixer audioMixer;
    public Image stagePreview;
    public GameObject controlsPanel;
    private int num = 0;

    void Start()
    {
        num = Random.Range(0, 2);

        narrator.clip = narratorClip[num];
        narrator.Play();
    }
    public void ConfirmSelection()
    {
        stagePreview.enabled = false;

        characterSelectPanel.SetActive(false);
        stageSelectPanel.SetActive(true);
    }
    public void BackToMainMenu()
    {
        characterSelectPanel.SetActive(false);
        stageSelectPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void SelectCharacter1()
    {
        SelectCharacter(0);
        Debug.Log("Personaje 1");
        GameManager.Instance.characterSelection = "Boxer";

    }

    public void SelectCharacter2()
    {
        SelectCharacter(1);
        Debug.Log("Personaje 2");
        GameManager.Instance.characterSelection = "Shoto";
    }

    public void SelectCharacter3()
    {
        //SelectCharacter(2);

        Debug.Log("Personaje 3");
    }

    public void SelectCharacter4()
    {
        //SelectCharacter(3);

        Debug.Log("Personaje 4");
    }

    void SelectCharacter(int index)
    {
        characterFoto.sprite = characterSprites[index];
        characterFoto.enabled = true;
        characterNombre.text = characterNames[index];
        characterNombre.enabled = true;
    }
    public void StartGame()
    {
        characterFoto.enabled = false;
        characterNombre.enabled = false;
        mainMenuPanel.SetActive(false);
        characterSelectPanel.SetActive(true);
    }
    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
    public void SetMusicVolume(float volume)
    {
        Debug.Log("Valor recibido por Music Slider: " + volume);

        audioMixer.SetFloat("MusicVolume",
            volume > 0.0001f ? Mathf.Log10(volume) * 20 : -80f);
    }

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFXVolume",
            volume > 0.0001f ? Mathf.Log10(volume) * 20 : -80f);
    }
    public void OpenControls()
    {
        mainMenuPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }
    public void CloseControls()
    {
        controlsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
}
