using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class JsonLesson2 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        string jsonstr = File.ReadAllText(Application.streamingAssetsPath+ "/Test2.json");//提取
        MrMeng mrMeng = JsonUtility.FromJson<MrMeng>(jsonstr);//转化反序列化
        print(mrMeng.students[1].age);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
