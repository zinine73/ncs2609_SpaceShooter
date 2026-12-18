using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MonsterCtrl : MonoBehaviour
{
    // 몬스터의 상태 정보
    public enum State
    {
        IDLE,
        TRACE,
        ATTACK,
        DIE
    }
    const int SCORE_DIE = 100;      // 몬스터 죽일때 얻는 점수
    const int DEFAULT_HP = 100;     // 몬스터의 초기 HP 값
                     
    [SerializeField] State state = State.IDLE;
    [SerializeField] float traceDist = 10.0f;
    [SerializeField] float attackDist = 2.0f;
    [SerializeField] bool isDie = false;
    Transform monsterTr;
    Transform playerTr;
    NavMeshAgent agent;
    Animator anim;
    GameObject bloodEffect;
    int hp = DEFAULT_HP;
    // Animator 파라미터의 해시값 추출
    readonly int hashTrace = Animator.StringToHash("IsTrace");
    readonly int hashAttack = Animator.StringToHash("IsAttack");
    readonly int hashHit = Animator.StringToHash("Hit");
    readonly int hashPlayerDie = Animator.StringToHash("PlayerDie");
    readonly int hashSpeed = Animator.StringToHash("Speed");
    readonly int hashDie = Animator.StringToHash("Die");

    void OnEnable()
    {
        // 이벤트 발생 시 수행할 함수 연결
        PlayerCtrl.OnPlayerDie += this.OnPlayerDie;
        StartCoroutine(CheckMonsterState());
        StartCoroutine(MonsterAction());
    }

    void OnDisable()
    {
        // 기존에 연결된 함수 해제
        PlayerCtrl.OnPlayerDie -= this.OnPlayerDie;
    }

    void Awake()
    {
        monsterTr = GetComponent<Transform>();
        playerTr = GameObject.FindWithTag("PLAYER").GetComponent<Transform>();
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        anim = GetComponent<Animator>();
        bloodEffect = Resources.Load<GameObject>("BloodSprayEffect");
    }

    void Update()
    {
        // 목적지까지 남은 거리로 회전 여부를 판단
        if (agent.remainingDistance >= 2.0f)
        {
            // 에이전트 이동 방향
            Vector3 direction = agent.desiredVelocity;
            // 회전 각도(쿼터니언) 산출
            Quaternion rot = Quaternion.LookRotation(direction);
            // 구면 선형보간 함수로 회전 처리    
            monsterTr.rotation = Quaternion.Slerp(monsterTr.rotation,
                                                rot,
                                                Time.deltaTime * 10.0f);
        }
    }

    IEnumerator CheckMonsterState()
    {
        while (!isDie)
        {
            yield return new WaitForSeconds(0.3f);
            if (state == State.DIE) yield break;
            float distance = Vector3.Distance(playerTr.position, monsterTr.position);
            if (distance <= attackDist)
            {
                state = State.ATTACK;
            }
            else if (distance <= traceDist)
            {
                state = State.TRACE;
            }
            else
            {
                state = State.IDLE;
            }
        }
    }

    IEnumerator MonsterAction()
    {
        while (!isDie)
        {
            switch (state)
            {
                case State.IDLE:
                    agent.isStopped = true;
                    anim.SetBool(hashTrace, false);
                    break;
                case State.TRACE:
                    agent.SetDestination(playerTr.position);
                    agent.isStopped = false;
                    anim.SetBool(hashTrace, true);
                    anim.SetBool(hashAttack, false);
                    break;
                case State.ATTACK:
                    anim.SetBool(hashAttack, true);
                    break;
                case State.DIE:
                    isDie = true;
                    agent.isStopped = true;
                    anim.SetTrigger(hashDie);
                    SetCollider(false);
                    // 일정 시간 대기 후 오브젝트 풀링으로 환원
                    yield return new WaitForSeconds(3.0f);
                    // 사망 후 다시 사용될 때를 위해 hp 값 초기화
                    hp = DEFAULT_HP;
                    isDie = false;
                    SetCollider(true);
                    // 몬스터를 비활성화
                    state = State.IDLE;
                    this.gameObject.SetActive(false);
                    break;
            }
            yield return new WaitForSeconds(0.3f);
        }
    }

    void SetCollider(bool value)
    {
        // 몬스터의 Collider component 활성화/비활성화
        GetComponent<CapsuleCollider>().enabled = value;
        // 몬스터 양손의 Collider 활성화/비활성화
        SphereCollider[] punchs = this.GetComponentsInChildren<SphereCollider>();
        foreach (var item in punchs)
        {
            item.enabled = value;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("BULLET"))
        {
            // 총알 삭제
            Destroy(collision.gameObject);
        }
    }

    // 레이캐스트를 사용해 데미지를 입히는 로직
    public void OnDamage(Vector3 pos, Vector3 normal)
    {
        if (state == State.DIE) return;
        // 피격 애니메이션 실행
        anim.SetTrigger(hashHit);
        // 총돌지점의 법선벡터
        Quaternion rot = Quaternion.LookRotation(normal);
        // 혈흔효과 생성
        ShowBloodEffect(pos, rot);
        // 몬스터 hp 차감
        hp -= 10;
        if (hp <= 0)
        {
            state = State.DIE;
            // 사망했으니 점수 추가
            GameManager.Instance.DisplayScore(SCORE_DIE);
        }
    }

    void ShowBloodEffect(Vector3 pos, Quaternion rot)
    {
        // 혈흔효과 생성
        GameObject blood = Instantiate<GameObject>(bloodEffect,
            pos, rot, monsterTr);
        Destroy(blood, 1.0f);
    }
    void OnDrawGizmos()
    {
        if (state == State.TRACE)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, traceDist);
        }
        if (state == State.ATTACK)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackDist);
        }
    }

    void OnPlayerDie()
    {
        // 몬스터의 상태를 체크하는 코루틴 함수를 모두 정지
        StopAllCoroutines();
        // 추적을 정지하고 애니메이션을 실행
        // 이미 죽은 적은 제외
        if (!isDie)
        {
            agent.isStopped = true;
            anim.SetFloat(hashSpeed, Random.Range(0.8f, 1.2f));
            anim.SetTrigger(hashPlayerDie);
        }
    }
}
