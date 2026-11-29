using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
using System.IO;
public class Student2
{
    public int age;
    public string name;
    public Student2()
    {
    }
    public Student2(int a, string n)
    {
        age = a;
        name = n;
    }
}
public class MrMeng2
{
    public int age;
    public string name;
    public float weight;
    public double weight2;
    public int[] ints;
    public List<int> ids;
    public List<Student2> students;

    public Dictionary<string, int> counts;
    public Dictionary<string, string> counts2;

    public Student2 xiaoming;
    private int a = 3;
    protected int b = 1;
}
public class Lit : MonoBehaviour
{
    MrMeng2 m = new MrMeng2();
    private void Awake()
    {
        m.age = 1;
        m.name = "mengyuan";
        m.weight = 1.2f;
        m.weight2 = 1.21;
        m.ints = new int[] { 1, 2 };
        m.ids = new List<int>() { 1, 2 };
        m.students = new List<Student2>() { new Student2(1, "saobi"), new Student2(2, "jiba") };
        m.counts = new Dictionary<string, int>() { { "1", 2 }, { "2", 4 } };
        m.counts2 = new Dictionary<string, string>() { { "meng", "x" } };
        m.xiaoming = new Student2(1, "yindi");
        int[] a = { 1, 2 };
        string str = JsonMapper.ToJson(m);
        string str2 = JsonMapper.ToJson(a);
        File.WriteAllText(Application.streamingAssetsPath+"/litjson1.json",str);
        File.WriteAllText(Application.streamingAssetsPath+"/litjson2.json",str2);
        MrMeng2 mm   = JsonMapper.ToObject<MrMeng2>(str);
        int[] a2   = JsonMapper.ToObject<int[]>(str2);
        print(mm.counts["1"]);
        print(a2[0]);


    }
    }
