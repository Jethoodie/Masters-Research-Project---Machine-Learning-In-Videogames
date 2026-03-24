import random
import math

fi = open("LearningTable.txt")
table = [0, 2, 0, 0]
print(table)

for line in fi:
    values = (line.strip('\r\n').split(","))
    values = [int(v) for v in values]
    table = [t + v for t,v in zip(table, values)]
    print(table)
fi.close()

fi = open("LearningTable.txt", "a")

"""moveSet = {}

for item in table:
    moveSet[item[0]] = item[1]

print(moveSet)"""

pHP = bHP = 100

def Alg1(pLEN, table):
    Result = ""
    Trials = table[0] + table[1] + table[2] + table[3]
    T5 = 100 - Trials
    if T5 < 0: T5 = 0
    else: Trials = 100

    T1 = math.floor(table[0]/Trials)
    T2 = T1 + math.floor(100*table[1]/Trials)
    T3 = T2 + math.floor(100*table[2]/Trials)
    T4 = T3 + math.floor(100*table[3]/Trials)
    print(T1, T2, T3, T4)
    
    for i in range(0,pLEN):
        nNum = random.randint(0,100)
        if nNum <= T1:
            Result += 'S'
        elif nNum <= T2:
            Result += 'D'
        elif nNum <= T3:
            Result += 'H'
        elif nNum <= T4:
            Result += 'L'
        else:
            Result += random.choice(["S", "D", "H", "L"])
    print(Result)
    return Result
    

    


def Alg2(pA):
    return


while pHP > 0 and bHP > 0:
    """We're gonna have create an attack pattern here
    We're gonna start with a position, UDLR
    After that we're gonna have to create some sequence of attack too:
    We'll have 4 major moves, Shield, Light, Heavy, or Dash - LHSD
    We'll note that a a shield blocks a light attack, but breaks and stuns under a heavy one
    A dash can avoid a heavy attack but not a light one
    We'll make a heavy attack do 10 damage, and a light one do 5
    And if both players attack, the damage is dealt to both players
    We want the bot to be able to successfully guess the player attack pattern
    """
    pAttack = input("Input Attack Pattern:").strip(" ").upper()
    pPos = pAttack[0]
    #bAttack = "S" * len(pAttack)
    bAttack = Alg1(len(pAttack), table)

    #print(pPos) 

    #In essence I want to generate a P2 string, and then we'll compare them
    """
    Algorithm version 1: We're going to treat every attack as independent
    Key Details: the probability of each move to start will be equal
    Key Details 2: the more moves we have to base this on, the less random the attacks
    """



    pCC = bCC = False
    #This for loop contains the attack interactions post string calculation:
    for l1,l2 in zip(pAttack, bAttack): 
        print(l1, l2)

        #First we check the stun interactions
        if bCC == True:
            if l1 == "L":
                bHP -= 5
            elif l1 == 'H':
                bHP -= 10
            bCC = False
            print("ATTACKED")
        elif pCC == True:
            if l2 == "L":
                pHP -= 5
            elif l2 == 'H':
                pHP -= 10
            pCC = False

        #Now we check to see the shield interactions: the only one that has a result is stunning
        elif l1 == 'S':
            if l2 == 'H':
                pCC = True
        elif l2 == 'S':
            if l1 == 'H':
                bCC = True
        #Now we check to see dash interactions
        elif l1 == 'D':
            if l2 == 'L':
                pHP -= 5
        elif l2 == 'D':
            if l1 == 'L':
                bHP -= 5
        #Now the only possible interactions will have dmg to each other:
        else:
            if l1 == 'H':
                bHP -= 10
            if l2 == 'H':
                pHP -= 10
            if l1 == 'L':
                bHP -= 5
            if l2 == 'L':
                pHP -= 5

    newVals = [0, 0, 0, 0]
    for l1 in pAttack:
        if l1 == 'L': newVals[0] = newVals[0] + 1
        elif l1 == 'H': newVals[1] = newVals[1] + 1
        elif l1 == 'S': newVals[2] = newVals[2] + 1
        elif l1 == 'D': newVals[3] = newVals[3] + 1
        
        

    print(pHP, bHP, pCC, bCC)  #round information
            
#Append the players most used attacks
newValsStr = [str(i) for i in newVals]
nL = ",".join(newValsStr)
#print(nL)
fi.write(nL + '\n')
fi.close()

if pHP <= 0:
    print("Bot Win")
else:
    print("Player Win")


    
    

