using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;

public class MainManager : MonoBehaviour
{
    
    public static MainManager Instance;  
    //Data to persist through scenes
    public bool botState = true;
    public SaveData data = new SaveData();
    public int currentSaveFile;
    Combo newComb;
    string path;


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        //LoadStoredData(1);
        //Debug.Log("Data Loaded");
    }


    public void botStateChange(){
        botState = !botState;
        Debug.Log(botState);
    }


    [Serializable]
    public class SaveData
    {
        public List<Combo> ComboList = new List<Combo>{};
    }

    public Combo MakeCombo(bool isO, List<string> cList, float sucVal, int staCost, int dmgVal)
    {
        Combo madeComb = new Combo();
        madeComb.Index = Instance.data.ComboList.Count;
        madeComb.isOffence = isO;
        madeComb.comboStr = cList;
        madeComb.successVal = sucVal;
        madeComb.stamCost = staCost;
        madeComb.maxDmg = dmgVal;
        return madeComb;
    }

    public void SaveStoredData()
    {
        string json = JsonUtility.ToJson(data, true);
        if (path != null){File.WriteAllText(path, json);}
        //File.WriteAllText(Application.persistentDataPath + "/savefile1.json", json);
        Debug.Log("Saved data to " + path);

    }

    public void LoadStoredData(int SaveNum)
    {
        currentSaveFile = SaveNum;
        //path = Application.persistentDataPath + "/savefile2.json";
        if      (currentSaveFile == 1){path = Application.persistentDataPath + "/savefile1.json";}
        else if (currentSaveFile == 2){path = Application.persistentDataPath + "/savefile2.json";}
        else if (currentSaveFile == 3){path = Application.persistentDataPath + "/savefile3.json";}
        else {Debug.Log("Pathfinding FAILED");}
        
        Debug.Log(path);

        if (File.Exists(path))
        {
            Debug.Log("Loading to Path");
            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<SaveData>(json);
        }
        else
        {
            data = new SaveData();
            newComb = new Combo
            {
                Index = data.ComboList.Count,
                isOffence = false,
                comboStr = new List<string>{"DT", "L", "H"},
                successVal = 50f,
                stamCost = 25,
                maxDmg = 22
            };

            data.ComboList.Add(newComb);

            data.ComboList.Add(MakeCombo(true, new List<string>{"DT","H","H"}, 50f, 25, 30));
        }
        Debug.Log("Data Loaded");
    }

    public void UpdateCombo(int index, int dmgDealt, float completionRate)
    {
        data.ComboList[1].runCount = 1;
        //I'll need to come up with an average calculation for successVal
        //Also note to self to add completion rate to my Combo
    }

    public int DecideOnCombo(bool isAttack)
    {
        //To incorporate
        return data.ComboList[0].Index;
    }

    public int DecideOnAction()
    {
        //To incorporate
        return 1;
    }

}



