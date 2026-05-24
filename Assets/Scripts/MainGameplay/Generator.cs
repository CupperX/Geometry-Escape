using System.Collections.Generic;
using UnityEngine;

public class PassData
{
    public float firstPassCoord;
    public bool isSecondPass = false;
    public float secondPassCoord=-50;
}

[CreateAssetMenu(fileName = "NewGeneratorSpecific", menuName = "Generator Specific", order = 51)]
public class Generator : ScriptableObject
{
    public float platformWidth;
    public float passHalfWidth;
    public int numberOfPositions;
    public float[] Positions;
    public Queue<PassData> passQueue=new Queue<PassData>();
    public int minDistanceBetweenPasses;
    public float localScaleX;

    [Header("Prefabs")]
    public GameObject PlatformPrefab;
    public GameObject PassPrefab;

    public void Start()
    {
        //platformWidth = Screen.width;
        platformWidth = PlatformPrefab.transform.localScale.x;
        passHalfWidth = platformWidth / (numberOfPositions * 2f);
        localScaleX = passHalfWidth / platformWidth;
        Positions = new float[numberOfPositions];
        float step = (platformWidth - passHalfWidth * 2f) / (numberOfPositions - 1);
        float halfPlatform = platformWidth / 2;
        for(int i = 0; i < numberOfPositions; i++)
        {
            Positions[i] = -halfPlatform +  passHalfWidth + (step * i);
        }
    }
    public void GeneratePlatform()
    {
        int passCount = Random.Range(0, 2);
        int firstPassPos = Random.Range(0,numberOfPositions);
        PassData passData = new PassData { firstPassCoord = Positions[firstPassPos] };
        //int secondPassPos=-1;
        if (passCount > 1)
        {
            //int secondPassPos;

            if (firstPassPos >= 5)
            {
                // Если позиция первого прохода 5 и больше
                int minPos = 0;
                int maxPos = firstPassPos - minDistanceBetweenPasses;

                if (maxPos >= minPos)
                {
                    passData.isSecondPass = true;
                    passData.secondPassCoord = Positions[Random.Range(minPos, maxPos + 1)];
                }
            }
            else
            {
                // В ином случае
                int minPos = firstPassPos + minDistanceBetweenPasses;
                int maxPos = numberOfPositions;

                if (minPos <= maxPos)
                {
                    passData.isSecondPass = true;
                    passData.secondPassCoord = Positions[Random.Range(minPos, maxPos)];
                }
                    
                
            }

            
        }
        passQueue.Enqueue(passData);
    }
}
