using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine.SceneManagement;
//using Random;
using Random = System.Random;
using MS = MoveStatus;
public class MainManager : MonoBehaviour
{
    
    public static MainManager Instance; 
    public static PlayerCombat InstancePC;
    public static EnemyCombat InstanceEC; 
    //Data to persist through scenes
    public bool botState = true;
    public SaveData data = new SaveData();
    public int currentSaveFile;
    Combo newComb;
    string path;
    float lastDashTime;
    public int winnerNum;
    public Canvas HSC;
    public GameObject HS;
    public GameObject SFC;
    public float startTime;
    float threshold = 0;
    public int eHealthInstance;
    public int pHealthInstance;
    public bool inDef = false;

    int currentComboIndex;
    public int attacksLanded = 0;
    public int blocksLanded = 0;

    //Note this is ordered by 1: Agg, 2: Dist, 3: ASD values
    int[,,] ASDtbl = new int[,,] {
        {{70, 10, 320},{75, 75, 250},{20, 280, 100}},
        {{180, 40, 180},{150, 100, 150},{100, 250, 50}},
        {{320, 10, 70},{250, 125, 25},{300, 100, 0}}};

    float [,][] closeDtbl = new float[,][]{
        {new float[]{100,0,0},new float[]{100,0,0}, new float[]{100,0,0}},
        {new float[]{10,65,25},new float[]{35,45,15},new float[]{50,45,5}},
        {new float[]{0,25,75},new float[]{30,35,35},new float[]{35,50,15}}};

    List<MoveStatus> MoveStates = new List<MoveStatus>{MS.DecideO, MS.DT, MS.Approach, MS.Stay, MS.Jump, MS.Away, MS.DA, MS.DecideD};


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
    public void EnableBot(){botState = true;}
    public void DisableBot(){botState = false;}


    [Serializable]
    public class SaveData
    {
        public float aggressionScore = 50f;
        public float defenceSuccess;
        public int gamesPlayed;
        public int gamesWon;
        public List<bool> LastWins = new List<bool>{false,false,false,false,false};
        public List<Combo> ComboList = new List<Combo>{};
    }

    public Combo MakeCombo(bool isO, List<string> cList, float sucVal, int staCost, int dmgVal)
    {
        Combo madeComb = new Combo{
            Index = Instance.data.ComboList.Count,
            isOffence = isO,
            comboStr = cList,
            successVal = sucVal,
            stamCost = staCost,
            maxDmg = dmgVal
        };
        return madeComb;
    }

    public void SaveStoredData()
    {
        string json = JsonUtility.ToJson(data, true);
        //if (path != null){File.WriteAllText(path, json);}
        File.WriteAllText(path, json);
        //File.WriteAllText(Application.persistentDataPath + "/savefile1.json", json);
        //Debug.Log("Saved data to " + path);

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
            //Debug.Log("Loading to Path");
            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<SaveData>(json);
        }
        else
        {
            //data = new SaveData();
            //newComb = new Combo
            //{
            //    Index = data.ComboList.Count,
            //    isOffence = false,
            //    comboStr = new List<string>{"DT", "L", "H"},
            //    successVal = 50f,
            //    stamCost = 25,
            //    maxDmg = 22
            //};

            //data.ComboList.Add(newComb);

            //data.ComboList.Add(MakeCombo(true, new List<string>{"H","L"}, 50f, 25, 30));
            //data.ComboList.Add(MakeCombo(true, new List<string>{"L","L","H"}));
            //data.ComboList.Add(MakeCombo)(false, new List<string>{"DA","S0.5"});
            //data.ComboList.Add(MakeCombo)(false, new List<string>{"S1,0","DA"});
            data = makeNewSaveData();
        }
        //Debug.Log("Data Loaded");

        int len = data.ComboList.Count;
        //Debug.Log("LENGTH IS " + len);

        foreach (Combo comb in data.ComboList) threshold += ((float)comb.successVal)/len;
        //Debug.Log("THRESHOLD IS: " + threshold);
    }

    public void UpdateCombo()
    {
        Combo cc = data.ComboList[currentComboIndex];
        int dmgDealt = pHealthInstance - InstancePC.currentHealth;
        //data.ComboList[index].runCount += 1;
        //I'll need to come up with an average calculation for successVal
        //Also note to self to add completion rate to my Combo

        cc.runCount += 1;
        //Debug.Log("SV is meant to be " + (1f/cc.runCount)*(dmgDealt/cc.maxDmg) + ((cc.runCount-1f)/cc.runCount)*cc.successVal);
        if (cc.isOffence) cc.successVal = (1f/cc.runCount)*(dmgDealt/cc.maxDmg) + ((cc.runCount-1f)/cc.runCount)*cc.successVal;
        else if(attacksLanded + blocksLanded >0){
            cc.successVal = (1f/cc.runCount)*(blocksLanded/(attacksLanded + blocksLanded)) 
            + ((cc.runCount-1f)/cc.runCount)*cc.successVal;}
        inDef = false;
        blocksLanded = 0;
        attacksLanded = 0;

        //Debug.Log("Dmg dealt was "+ pHealthInstance + " - " + InstancePC.currentHealth + " = " + dmgDealt);
        Debug.Log("NEW SV is " + cc.successVal);

        //data.ComboList[currentComboIndex] = cc;

    }

    public int DecideOnCombo(bool isAttack)
    {
        var rand = new Random();
        //return data.ComboList[0].Index;
        List<int> SelectableCombos = new List<int>{};
        List<float> ComboScores = new List<float>{};
        foreach (Combo combo in data.ComboList){
            if (combo.isOffence == isAttack){
                SelectableCombos.Add(combo.Index);
                ComboScores.Add(combo.successVal);
            }
        }
        int numPicked = rand.Next(Mathf.FloorToInt(ComboScores.Sum()));
        //Debug.Log("Random Move is " + numPicked);
        float numChecked = ComboScores[0];
        //Debug.Log("Move Sum is " + ComboScores.Sum());
        //Debug.Log("Num of Combos is " + ComboScores.Count());
        int returnIndex = 0;
        while (numPicked >= numChecked){returnIndex += 1; numChecked += ComboScores[returnIndex];}
        //Debug.Log("Attack Index is " + SelectableCombos[returnIndex]);
        //Debug.Log(SelectableCombos[0]);
        pHealthInstance = InstancePC.currentHealth;
        currentComboIndex = returnIndex;
        return (SelectableCombos[returnIndex]);


    }

    public int DecideOnAction()
    {
        //To incorporate
        //Not sure if I even need this now??
        return 1;
    }

    public MoveStatus DecideOnMove(float distance, int stamina){
        Debug.Log(data.aggressionScore);
        var rand = new Random();
        int randWeight = 400;
        float AggMove;
        float StayMove;
        float DefMove;
        //return MS.DecideD;
        //Current line is just random
        //return(MoveStates[rand.Next(5)]);
        //The first goal is basically to decide if we do something aggressive or not?
        //Will be based on 2 factors, Distance, AggFactor.
        //We assign to each state maybe a number? We then scroll through and decide based on that number and a random bool what we do?

        //3 Stages: 1: Distribute between attack, taunt, defend the 400. Stage 2: In each segment, distribute the allocations between each state. 
        //e.g. if the player is close enough to the bot, it's likely to do a combo. If not, it's likely to approach. 
        //Similary, on D, if it's far away, it's more likely to stay, but if it's close it's likely to defend, or run away if aggression factor is low?
        //We need a third factor for the bot's defence success? If it's high then it's more likely to defend? If it's low it's more likely to just run away?

        int simpDist = SimpleDistance(distance);
        //Debug.Log("SIMP DIST IS" + simpDist);

        //Calculating Stay First:

        
        //Note this isn't actually normalised, but between 0 and 2. It'll be needed like that but we'll jus subtract 1 if need be.
        float NormalAgg = (data.aggressionScore / 100)*2;

        //Normalisation of what to do:
        if (NormalAgg <= 1){
            AggMove = Mathf.FloorToInt(Mathf.Lerp(ASDtbl[0, simpDist, 0],ASDtbl[1, simpDist, 0],NormalAgg));
            DefMove = Mathf.FloorToInt(Mathf.Lerp(ASDtbl[0, simpDist, 2],ASDtbl[1, simpDist, 2],NormalAgg));
            //StayMove= Mathf.Lerp(ASDtbl[0, simpDist, 2],ASDtbl[1, simpDist, 1],NormalAgg);
            StayMove = randWeight - AggMove - DefMove;
        } else
        {
            AggMove = Mathf.FloorToInt(Mathf.Lerp(ASDtbl[1, simpDist, 0],ASDtbl[2, simpDist, 0],NormalAgg-1));
            DefMove = Mathf.FloorToInt(Mathf.Lerp(ASDtbl[1, simpDist, 2],ASDtbl[2, simpDist, 2],NormalAgg-1));
            //StayMove= Mathf.Lerp(ASDtbl[1, simpDist, 2],ASDtbl[2, simpDist, 1],NormalAgg-1);
            StayMove = randWeight - AggMove - DefMove;
        }
        int numPicked = rand.Next(randWeight);

        //Debug.Log(AggMove + " " + StayMove + " " + DefMove);

        if (numPicked <= AggMove){
            //Do Aggressive Action
            if (simpDist == 0){return MS.DecideO;}
            else if (simpDist == 1){return MS.Approach;}
            {
                if (lastDashTime + 0.5f >= Time.time) return MS.Approach;
                if (stamina <50)stamina = 0; else stamina -= 50; 
                int DashLimit = Mathf.FloorToInt( stamina * data.aggressionScore*0.015f);

                numPicked = rand.Next(100);

                if (numPicked <= DashLimit) return MS.DT;

                return MS.Approach;

            }
        }
        else if (numPicked <= StayMove + AggMove){
            //Do Taunt
            //Out of 150 trials, we'll have a aggFactor/150 chance of taunting
            numPicked = rand.Next(150);
            if (numPicked <= data.aggressionScore){return MS.Jump;}
            else {return MS.Stay;}
        }
        else{
            //Do Defence Action
            if (simpDist == 2){return MS.Away;}
            else if(simpDist == 0){
                //return MS.DecideD;
                if (stamina == 0) return MS.Away;
                int indS;
                int indA;
                float normStam;
                if (stamina <= 50) {indS = 0; normStam = stamina/50;}
                else {indS = 1; normStam = stamina/50 - 1;}

                if (NormalAgg <= 1){indA = 0;}
                else {indA = 1; NormalAgg -= 1;}

                //Lerp between boundaries (based on stamina)
                float [] lowBound = LerpArray(closeDtbl[indA, indS], closeDtbl[indA+1, indS], normStam);
                float [] highBound = LerpArray(closeDtbl[indA, indS+1], closeDtbl[indA+1, indS+1], normStam);
                //Lerp the final value.
                float [] probs = LerpArray(lowBound,highBound,NormalAgg);
                //Random based result
                numPicked = rand.Next(100);

                //Debug.Log("Defence number is: " + numPicked);

                if (numPicked <= probs[0]) return MS.Away;
                else if (numPicked <= probs[0] + probs[1]) return MS.DA;
                inDef = true;
                attacksLanded = 0;
                blocksLanded = 0;
                return MS.DecideD;


            }
            else //(simpDist == 1) TO IMPLEMENT
            {
                //IF Stam High + Def high, dash away, Otherwise walk away?

                numPicked = rand.Next(100);

                int DashLimit = Mathf.FloorToInt( stamina * (100 - data.aggressionScore)*0.015f);

                if (numPicked <= DashLimit) return MS.DA;
                return MS.Away;
            }
        }

        //Below is the initial code to determine a random move:
        //List<int> StateSelector = new List<int>{85,40,60,50,25,60,40,40};
        //int numPicked = rand.Next(randWeight);
        //int numChecked = StateSelector[0];
        //int stateReturn = 0;
        //while (numPicked >= numChecked){stateReturn += 1; numChecked += StateSelector[stateReturn];}
        //Debug.Log(numPicked);
        //Debug.Log(MoveStates[stateReturn]);
        //return(MoveStates[stateReturn]);
    }


    private float[] LerpArray(float[] low, float[] high, float p){
        float[] result = new float[3];
        result[0] = Mathf.Lerp(low[0], high[0],p);
        result[1] = Mathf.Lerp(low[1], high[1],p);
        result[2] = Mathf.Lerp(low[2], high[2],p);
        return result;  
    }

    public float ChooseWaitTime(){
        var rand = new Random();
        int lB = 5; 
        int hB = Mathf.FloorToInt(5 + 10*(100 - Math.Abs(50-data.aggressionScore))/100);

        return rand.Next(lB, hB)/10f;
    }

    public int SimpleDistance(float distance){
        if (Math.Abs(distance) < 2){ return 0;}
        else if (Math.Abs(distance) < 4.5){ return 1;}
        else {return 2;}
    }

    public int InRange(float distance, bool isHeavy){
        //returns 0 if in range, 1 if very close to range (within 0.2 seconds of moving?)
        //2 if neither.
        if (!isHeavy){
            if (Math.Abs(distance) <= 1.4f) return 0;
            else if (Math.Abs(distance) <= 2.9f) return 1;
            return 2;
        }
        else {
            if (Math.Abs(distance) <= 2f) return 0;
            if (Math.Abs(distance) <= 3.5f) return 1;
            return 2;
        }
    }

    public float MoveToPlayerLoc (float distance, float playerLoc, bool isHeavy){
        if (isHeavy) {
            if (distance > 0) return playerLoc + 0.8f;
            return  playerLoc - 0.8f;
        }
        if (distance > 0) return playerLoc + 0.4f;
        return  playerLoc - 0.4f;        
    }

    public bool FacingPlayer (float dist, bool facingRight)
    {
        if ((dist > 0 && !facingRight) || (dist <= 0 && facingRight)){return true;}
        return false;
    }

    public void RoundEnd (bool playerDead)
    {
        //Store saved data
        //Here need to add an update data?
        if (botState) {
            data.LastWins.Add(playerDead);
            UpdateAggression(playerDead);
            data.LastWins.RemoveAt(0);
            data.gamesPlayed ++;
            SaveStoredData();
        }

        winnerNum = 0;
        if (playerDead) winnerNum += 1;
        if (botState) winnerNum += 2;

        //Debug.Log(winnerNum);


        //Go to next scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ClickPlayButton()
    {

        if (botState) {
            HS.SetActive(false); 
            SFC.SetActive(true);}
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        startTime = Time.time;



    }

    public void UpdateAggression(bool bWin)
    {
        float weight = 0;
        float targetAggro;
        int LastWins = 0;
        float endTime = Time.time;
        float gameTime = endTime - startTime;

        float threshshort = 40f;
        float threshlong = 140f;
        float threshgap = threshlong - threshshort;


        //Player Wins:
        if (!bWin)
        {
            Debug.Log("Player Wins");
            if (gameTime <= threshshort) {weight = Mathf.Lerp(50,10,gameTime/threshshort); targetAggro = 0;}
            else if (gameTime <= threshlong) { weight = Mathf.Lerp(10,30,(gameTime-threshshort)/threshgap); targetAggro = 100*(gameTime-threshshort)/threshgap;}
            else {weight = 30; targetAggro = 100;}
        }
        //Bot Wins:
        else
        {
            Debug.Log("Bot Wins");
            if (gameTime <= threshshort) return;
            else if (gameTime <= threshlong) { weight = Mathf.Lerp(0,50,(gameTime-threshshort)/threshgap); targetAggro = 100;}
            else {weight = 50; targetAggro = 100;}
        }

        //Now factor in past successes
        foreach (bool suc in data.LastWins)
        {
            if (suc) LastWins += 1;
        }

        //Debug.Log("Initial Score Weighting is " + weight);
        weight = weight*(5f-LastWins)/5;
        if (data.gamesPlayed > 0) weight *= 1-0.3f*(float)(data.gamesWon/data.gamesPlayed);

        //Debug.Log("New Score Weighting is " + weight);
        //Debug.Log("New Target Aggro is " + targetAggro);

        data.aggressionScore = (float)Mathf.FloorToInt(100*(data.aggressionScore * (100-weight)/100 + targetAggro * weight/100))/100f;
    }

    public void TakeCombo(List<string> comboList)
    {
        if (comboList.Count <= 2)
        {
            InstancePC.combo = new List<string>{};
            return;  
        } 
        int atkCounter = 0;
        int defCounter = 0;
        int stamCost = 0;
        int maxDmg = 0;
        int dmgDealt = eHealthInstance - InstanceEC.currentHealth;
        bool forceDef = false;

        var rand = new Random();
        float numPicked = rand.Next(0,100);
    
        if (numPicked >= 20 + 0.6*data.aggressionScore){comboList = ConvertCombo(comboList);
            forceDef = true;}

        foreach (string i in comboList)
        {
            if (i == "L") {maxDmg += InstancePC.LightDmg; atkCounter++; stamCost += 5;}
            else if (i == "H") {maxDmg += InstancePC.HeavyDmg; atkCounter++; stamCost += 15;}
            else if (i == "DT") {atkCounter ++; stamCost += 10;}
            else if (i == "DA") {defCounter ++; stamCost += 10;}
            else if (i.StartsWith("S")) defCounter ++;

        }
        //Determine if offence, take max dmg dealt, and take success value as ratio of dmg dealt
        float sVal = 100f*(float)dmgDealt/(float)maxDmg;
        float comboWorth = sVal;
        comboList.Add("E");
        //Debug.Log("Combo Worth is " + comboWorth);
        //Debug.Log("Combo Worth is also " +dmgDealt+ "/" +maxDmg);
        //Debug.Log(comboList.Count);
        //Debug.Log(string.Join(", ",comboList));
        //Debug.Log("Stealing Combo");
        if (comboWorth > threshold) {
            Debug.Log("ADDING COMBO");
            if (forceDef || defCounter > atkCounter)data.ComboList.Add(MakeCombo(false, comboList, 100, stamCost, maxDmg));
            else data.ComboList.Add(MakeCombo(true, comboList, sVal, stamCost, maxDmg));}
            
        InstancePC.combo = new List<string>{};
    }

    public List<string> ConvertCombo(List<string> comboList)
    {
        List<string> rVal = new List<string>{};
        foreach (string i in comboList)
        {
            if (i == "L") rVal.Add("S0.5");
            else if (i == "H") rVal.Add("DA");
            else if (i == "DT") rVal.Add("DA");
            else if (i == "DA") rVal.Add("0.5");
            else if (i.StartsWith("S"))
            {
                float sTime; float.TryParse(i.Substring(1), out sTime);
                if (sTime < 0.5) rVal.Add(i.Substring(1));
                else rVal.Add("H"); rVal.Add(string.Format("{0:0.0}", sTime-0.5));
            }
        }
        return rVal;
    }

    public SaveData makeNewSaveData(){
        SaveData data = new();
        Combo newComb = new Combo
        {
            Index = data.ComboList.Count,
            isOffence = false,
            comboStr = new List<string>{"L", "H"},
            successVal = 50f,
            stamCost = 20,
            maxDmg = 22
        };

        data.ComboList.Add(newComb);

        data.ComboList.Add(MakeCombo(true, new List<string>{"H","L"}, 50f, 20, 30));
        data.ComboList.Add(MakeCombo(true, new List<string>{"L","L","H"}, 50f, 25, 34));
        data.ComboList.Add(MakeCombo(false, new List<string>{"DA","S0.5"}, 50f, 5, 0));
        data.ComboList.Add(MakeCombo(false, new List<string>{"S1,0","DA"}, 50f, 5, 0));

        return data;

    }

    public void resetSaveData(int index)
    {
        if      (index == 1){path = Application.persistentDataPath + "/savefile1.json";}
        else if (index == 2){path = Application.persistentDataPath + "/savefile2.json";}
        else if (index == 3){path = Application.persistentDataPath + "/savefile3.json";}


        string json = JsonUtility.ToJson(makeNewSaveData(), true);
        File.WriteAllText(path, json);
        //File.WriteAllText(Application.persistentDataPath + "/savefile1.json", json);
        Debug.Log("Reset Data at " + path);
        
    }

    public float CalcTargetLoc(bool approach)
    {
        float pLoc = InstanceEC.move.GetPlayerLocation();
        float eLoc = InstanceEC.move.EnemyLoc.position.x;
        int simpDist = SimpleDistance(eLoc - pLoc);

        if (approach)
        {
            float distToP = 0;
            if (simpDist == 1)
            {
                //if +ve, eD - pD
                distToP = 0.8f;
            }
            else if (simpDist == 2)
            {
                distToP = 0.8f + 
                (Math.Abs(pLoc - eLoc)-0.8f)*(1 - 0.5f*(100f - data.aggressionScore)/100f);
            }
            if (pLoc >= eLoc) return pLoc - distToP;
            else return pLoc + distToP;
        }
        else {//Moving away

            if (simpDist == 0)
            {
                float distToMove = 8.4f*(1-0.6f*data.aggressionScore/100f);

                if (pLoc >= eLoc)
                {
                    if (pLoc - distToMove >= -8.4f) return pLoc - distToMove;
                    if (distToMove <= 4) return -8.4f;
                    return pLoc + distToMove;
                }
                if (pLoc + distToMove <= 8.4f) return pLoc + distToMove;
                if (distToMove <= 4) return 8.4f;
                return pLoc - distToMove;
            }
            else if (simpDist == 1)
            {
                
                float distToMove = 4f*(1-0.6f*data.aggressionScore/100f);

                if (pLoc >= eLoc)
                {
                    if (eLoc - distToMove >= -8.4f) return eLoc - distToMove;
                    if (distToMove <= 0.8) return -8.4f;
                    return pLoc + distToMove;
                }
                if (pLoc + distToMove <= 8.4f) return pLoc + distToMove;
                if (distToMove <= 0.8) return 8.4f;
                return pLoc - distToMove;
                
            }
            else //(simpDist == 2)
            {
                if (eLoc - pLoc > 0 && eLoc <= 8) return eLoc + 0.4f;
                else if (eLoc >= -8)return eLoc - 0.4f;
                return eLoc;
            }
        }
    }
}



