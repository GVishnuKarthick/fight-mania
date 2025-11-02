using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject optionsMenu;
    public GameObject selectCharacterAndStageMenu;
    public GameObject controlsMenu;

    void Start(){
        mainMenu.SetActive(true);
        selectCharacterAndStageMenu.SetActive(false);
        optionsMenu.SetActive(false);
        controlsMenu.SetActive(false);
    }
    public void PlayButtonClicked(){
        mainMenu.SetActive(false);
        selectCharacterAndStageMenu.SetActive(true);
    }
    public void OptionsButtonClicked(){
        optionsMenu.SetActive(true);
        mainMenu.SetActive(false);
    }
    public void ControlsButtonClicked(){
        mainMenu.SetActive(false);
        optionsMenu.SetActive(false);
        controlsMenu.SetActive(true);  
    }
    public void ExitButtonClicked(){
        Application.Quit();
    }
    public void BackButtonClicked(){
        mainMenu.SetActive(true);
        selectCharacterAndStageMenu.SetActive(false);
        optionsMenu.SetActive(false);
        controlsMenu.SetActive(false);
    }
    public void SelectCharacterClicked(string sceneName){
        SceneManager.LoadScene(sceneName);
    }
    public void SelectStageClicked(string sceneName){
        Time.timeScale=1f;
        SceneManager.LoadScene(sceneName);
    }
}
