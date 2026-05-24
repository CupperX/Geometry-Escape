using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Generator GeneratorAsset;
    public int timeSec;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //print(Screen.width);
        GeneratorAsset.Start();
        GeneratorAsset.GeneratePlatform();
        StartCoroutine(nameof(SpawnPlatforms));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator SpawnPlatforms()
    {
        while (true)
        {
            GeneratorAsset.GeneratePlatform();
            PassData passData = GeneratorAsset.passQueue.Dequeue();
            if (passData == null) continue;
            GameObject platform = Instantiate(GeneratorAsset.PlatformPrefab);
            platform.transform.position = new Vector2(0, transform.position.y);
            GameObject pass = Instantiate(GeneratorAsset.PassPrefab,platform.transform);
            pass.transform.position = new Vector2(passData.firstPassCoord,transform.position.y);
            pass.transform.localScale = new Vector2(GeneratorAsset.localScaleX * 2,1);
            if (passData.isSecondPass)
            {
                GameObject pass2 = Instantiate(GeneratorAsset.PassPrefab, platform.transform);
                pass.transform.position = new Vector2(passData.secondPassCoord, transform.position.y);
                pass.transform.localScale = new Vector2(GeneratorAsset.localScaleX * 2, 1);
            }
            yield return new WaitForSeconds(timeSec);
        }
    }
}
