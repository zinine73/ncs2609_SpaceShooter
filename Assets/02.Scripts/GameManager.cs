using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // 몬스터 출현 위치 list
    public List<Transform> points = new();
    // 몬스터 프리팹
    public GameObject monster;
    // 몬스터 생성 간격
    public float createTime = 3.0f;
    // 게임 종료 여부
    bool isGameOver;
    // 게임 종료 여부 프로퍼티
    public bool IsGameOver
    {
        //get { return isGameOver; }
        get => isGameOver;
        set
        {
            isGameOver = value;
            if (isGameOver)
            {
                CancelInvoke("CreateMonster");
            }
        }
    }
    // singleton
    public static GameManager Instance = null;
    void Awake()
    {
        // instance가 할당되지 않았을 경우
        if (Instance == null)
        {
            Instance = this;
        }
        // instance에 할당된 게 다를 경우
        else if (Instance != this)
        {
            Destroy(this.gameObject);
        }

        // 다른 씬에 넘어가도 삭제되지 않음
        DontDestroyOnLoad(this.gameObject);
    }
    void Start()
    {
        // GameObject spg = GameObject.Find("SpawnPointGroup");
        // if (spg != null)
        // {
        //     Transform spawnPointGroup = spg.GetComponent<Transform>();
        //     if (spawnPointGroup != null)
        //     {
        //         points = spawnPointGroup.GetComponentsInChildren<Transform>();
        //     }
        // }
        Transform spawnPointGroup = GameObject.Find("SpawnPointGroup")?.transform;
        //points = spawnPointGroup?.GetComponentsInChildren<Transform>();
        //spawnPointGroup?.GetComponentsInChildren(points);
        foreach (Transform point in spawnPointGroup)
        {
            points.Add(point);
        }
        // 일정한 시간 간격으로 함수를 호출
        InvokeRepeating("CreateMonster", 2.0f, createTime);
    }

    void CreateMonster()
    {
        // 랜덤 위치
        int idx = Random.Range(0, points.Count);
        // 몬스터 프리팹 생성
        Instantiate(monster, points[idx].position, points[idx].rotation);
    }
}
