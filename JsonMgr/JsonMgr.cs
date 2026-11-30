using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
using System.IO;
public enum JsonType//用哪一个Json模型？
{ 
JsonUnity,
LitJson

}

public class JsonMgr 
{
    private static JsonMgr instance = new JsonMgr();//单例化管理器，
    public static JsonMgr Instance => instance;

    public void SaveData(object data,string file,JsonType jsontype=JsonType.LitJson )//存储方法
    { 
    string path =Application.persistentDataPath + "/" + file+".json";//存储路径
        string jstr = "";//转化的Json字符
        switch (jsontype)
        { 
        case JsonType.JsonUnity:
              jstr =  JsonUtility.ToJson(data);
                break;
        case JsonType.LitJson:
                jstr = JsonMapper.ToJson(data);
                break;
        }
        File.WriteAllText(path,jstr);//把Json文件写入到指定路径;
    }
    public T LoadData<T>(string file, JsonType jsontype = JsonType.LitJson)where T : new()//读取方法
    {
        string path = Application.streamingAssetsPath + "/" + file + ".json";//存储路径先从默认路径找
        if (!File.Exists(path))
        {
            path = Application.persistentDataPath + "/" + file + ".json";//再从持久化路径找
        }
        if (!File.Exists(path))
        {
            return default(T);//要是还没有就返回此类型默认值
        }
        T data =new T();//实例化要返回的对象
        string jstr = File.ReadAllText(path);
        switch (jsontype)
        {
            case JsonType.JsonUnity:
               data = JsonUtility.FromJson<T>(jstr);
                break;
            case JsonType.LitJson:
               data = JsonMapper.ToObject<T>(jstr);
                break;
        }//两种读取方法
        return data;//返回值
    }
}
