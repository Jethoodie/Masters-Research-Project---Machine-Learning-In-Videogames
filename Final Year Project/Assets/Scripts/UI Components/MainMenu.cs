using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;



public class MainMenu : MonoBehaviour
{

    public GameObject HS;
    public GameObject SFC;
    
    public void PlayGame(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        MainManager.Instance.startTime = Time.time;

    }

    public void QuitGame(){
        Debug.Log("Quitting Game");
        Application.Quit();
    }

    public void OnClickPlayButton()
    {

        if (MainManager.Instance.botState) {
            HS.SetActive(false); 
            SFC.SetActive(true);}
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        MainManager.Instance.startTime = Time.time;

    }

    public void OnLoadSaveData(int saveNum)
    {
        MainManager.Instance.LoadStoredData(saveNum);
    }

    public void OnResetSaveData(int saveNum)
    {
        MainManager.Instance.resetSaveData(saveNum);
    }


}

    

