using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FireCtrl : MonoBehaviour
{
    // 총알 프리펩
    [SerializeField] GameObject bullet;
    [SerializeField] Transform bulletParent;
    // 총알 발사 좌표
    [SerializeField] Transform firePos;
    [SerializeField] AudioClip fireSfx;
    new AudioSource audio;
    // MuzzleFlash용 meshRenderer
    MeshRenderer muzzleFlash;
    bool isPlayerAlive = true;
    // Raycast 결과값을 지정하기 위한 구조체
    RaycastHit hit;

    void OnEnable()
    {
        // 이벤트 발생 시 수행할 함수 연결
        PlayerCtrl.OnPlayerDie += this.OnPlayerDie;
    }

    void OnDisable()
    {
        // 기존에 연결된 함수 해제
        PlayerCtrl.OnPlayerDie -= this.OnPlayerDie;
    }

    void OnPlayerDie()
    {
        isPlayerAlive = false;
    }

    void Start()
    {
        audio = GetComponent<AudioSource>();
        muzzleFlash = firePos.GetComponentInChildren<MeshRenderer>();
        muzzleFlash.enabled = false;
    }

    void Update()
    {
        Debug.DrawRay(firePos.position, firePos.forward * 10.0f, Color.green);
        // 마우스 왼쪽 버튼을 클릭했을 때 fire 함수 호출
        if (isPlayerAlive && Input.GetMouseButtonDown(0))
        {
            Fire();
            // Ray를 발사
            if (Physics.Raycast(firePos.position,   // 광선의 발사 원점
                                firePos.forward,    // 광선의 발사 방향
                                out hit,            // 광선에 맞은 결과 데이터
                                10.0f,              // 광선의 거리
                                1 << LayerMask.NameToLayer("MONSTER_BODY")))
                                //1 << 6))            // 감지하는 범위 레이어 마스크
            {
                Debug.Log($"Hit={hit.transform.name}");
                hit.transform.GetComponent<MonsterCtrl>()?.OnDamage(hit.point, hit.normal);
            }
        }        
    }

    // 특정 Layer만 삭제하는 법
    // int mask = (1 << LayerMask.NameToLayer("PLAYER"));
    // mask = ~mask;
    void Fire()
    {
        // Bullet 프리펩을 동적으로 생성(객체, 위치, 회전, 부모)
        var bul = Instantiate(bullet, 
            firePos.position, firePos.rotation, bulletParent);
        audio.PlayOneShot(fireSfx, 1.0f);
        // 가끔 스테이지를 벗어나는 총알 처리
        Destroy(bul, 5f);
        // 총구 화염효과 코루틴 함수 호출
        //StartCoroutine("ShowMuzzleFlash");
        StartCoroutine(ShowMuzzleFlash());
    }
    IEnumerator ShowMuzzleFlash()
    {
        Vector2 offset = new Vector2(Random.Range(0, 2),
                        Random.Range(0, 2)) * 0.5f;
        muzzleFlash.material.mainTextureOffset = offset;
        float angle = Random.Range(0, 360);
        muzzleFlash.transform.localRotation = Quaternion.Euler(0, 0, angle);
        float scale = Random.Range(1.0f, 2.0f);
        muzzleFlash.transform.localScale = Vector3.one * scale;
        muzzleFlash.enabled = true;
        yield return new WaitForSeconds(0.2f);
        muzzleFlash.enabled = false;
    }
}
