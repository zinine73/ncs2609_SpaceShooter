using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    const string KEY_TOT_SCORE = "TOT_SCORE";
    // 몬스터 출현 위치 list
    public List<Transform> points = new();
    // 몬스터를 미리 생성해 저장할 리스트 자료형
    public List<GameObject> monsterPool = new();
    // ObjectPool에 사용할 몬스터의 최대 개수
    public int maxMonsters = 10;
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
    //public TMP_Text scoreText;
    TMP_Text scoreText;
    int totScore = 0;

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

    public void InitGame()
    {   
        scoreText = GameObject.FindGameObjectWithTag("SCORE_TEXT")
            .GetComponent<TMP_Text>();
        GameObject.FindGameObjectWithTag("TO_MAIN")
            ?.GetComponent<Button>()
            .onClick.AddListener(ReturnMain);
        monsterPool.Clear();
        points.Clear();
        IsGameOver = false;
        // 몬스터 오브젝트 풀 생성
        CreateMonsterPool();
        Transform spawnPointGroup = GameObject.Find("SpawnPointGroup")?.transform;
        //points = spawnPointGroup?.GetComponentsInChildren<Transform>();
        //spawnPointGroup?.GetComponentsInChildren(points);
        foreach (Transform point in spawnPointGroup)
        {
            points.Add(point);
        }
        // 일정한 시간 간격으로 함수를 호출
        InvokeRepeating("CreateMonster", 2.0f, createTime);
        // 점수 출력
        totScore = PlayerPrefs.GetInt(KEY_TOT_SCORE, 0);
        DisplayScore(0);
    }

    void CreateMonster()
    {
        // 랜덤 위치
        int idx = Random.Range(0, points.Count);
        // 몬스터 프리팹 생성
        //Instantiate(monster, points[idx].position, points[idx].rotation);
        // 오브젝트풀에서 몬스터 추출
        GameObject mon = GetMonsterInPool();
        // 추출한 몬스터의 위치와 회전을 설정
        // if (mon != null)
        // {
        //     mon.transform.SetPositionAndRotation(
        //         points[idx].position, points[idx].rotation);
        //     mon.SetActive(true);
        // }
        mon?.transform.SetPositionAndRotation(
            points[idx].position, points[idx].rotation);
        // 추출한 몬스터를 활성화
        mon?.SetActive(true);
    }

    void CreateMonsterPool()
    {
        for (int i = 0; i < maxMonsters; i++)
        {
            // 몬스터 생성
            var mon = Instantiate(monster);
            // 몬스터의 이름을 지정
            //mon.name = "Monster_" + i.ToString("00");
            mon.name = $"Monster_{i:00}";
            // 몬스터 비활성화
            mon.SetActive(false);
            // 생성한 몬스터를 오브젝트 풀에 추가
            monsterPool.Add(mon);
        }
    }

    public GameObject GetMonsterInPool()
    {
        // 오브젝트풀의 처음부터 끝까지 순회
        foreach (var monster in monsterPool)
        {
            // 비활성화 여부로 사용 가능한 몬스터를 판단
            if (monster.activeSelf == false)
            {
                // 몬스터 반환
                return monster;
            }
        }
        return null;
    }

    public void DisplayScore(int score)
    {
        totScore += score;
        scoreText.text = $"<color=#0000ff>score:</color><color=#ff0000>{totScore:#,##0}</color>";
        PlayerPrefs.SetInt(KEY_TOT_SCORE, totScore);
    }

    public void ReturnMain()
    {
        IsGameOver = true;
        SceneManager.LoadScene("Main");    
    }

#if UNITY_EDITOR
    [MenuItem("SpaceShooter/Reset Score")]
    public static void ResetScore()
    {
        PlayerPrefs.SetInt(KEY_TOT_SCORE, 0);
        Debug.Log("Reset score...");
    }
#endif
}
