using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameDirector gameDirector;

    public int startHealth;
    private int _currentHealth;

    public HealthBar healthBar;

    public SpriteRenderer shadowSR;

    public LayerMask shadowLayerMask;

    private PlayerAnimator _playerAnimator;

    public Grenade grenadePrefab;
    public Transform leftHandBone;

    public float grenadeThrowForce;
    public float grenadeThrowUpForce;
    public LayerMask lookAtLayerMask;
    public float grenadeTorque;
    public bool isThrowingGrenade;

    public float grenadeCoolDown;
    private float _lastGrenadeThrowTime;



    private void Awake()
    {
        _playerAnimator = GetComponent<PlayerAnimator>();
    }

    public void RestartPlayer()
    {
        gameObject.SetActive(true);
        transform.position = Vector3.zero;
        _currentHealth = startHealth;
        healthBar.SetFillAmount(1);
        _playerAnimator.ChangeAnimationState("Idle");
        shadowSR.enabled = true;
        GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
    }

    public void GetHit(int damage)
    {
        _currentHealth -= damage;
        healthBar.SetFillAmount((float)_currentHealth / startHealth);
        if (_currentHealth <= 0)
        {
            gameDirector.LevelFailed(2);
            _playerAnimator.ChangeAnimationState("Die");
            shadowSR.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Potion"))
        {
            other.gameObject.SetActive(false);
            gameDirector.LevelCompleted();
            gameDirector.fXManager.PlayPotionCollectedPS(other.transform.position);
            _playerAnimator.ChangeAnimationState("Drink");
            gameDirector.audioManager.PlayPositiveAS();
        }
    }

    private void Update()
    {
        CheckIfFellDown();
        SetShadowPositionAndScale();

        gameDirector.uIManager.grenadeCoolDownUI.SetFillBar((Time.time - _lastGrenadeThrowTime) / grenadeCoolDown);

        if (Input.GetMouseButtonDown(1) && Time.time - _lastGrenadeThrowTime > grenadeCoolDown)
        {
            StartCoroutine(ThrowGrenade());
        }
    }

    IEnumerator ThrowGrenade()
    {
        _lastGrenadeThrowTime = Time.time;
        _playerAnimator.ChangeAnimationState("ThrowGrenade");
        isThrowingGrenade = true;


        if (Physics.Raycast(Camera.main.transform.position,
        Camera.main.ScreenPointToRay(Input.mousePosition).direction,
        out RaycastHit hit, 40, lookAtLayerMask))
        {
            yield return new WaitForSeconds(.5f);

            var targetPos = hit.point;
            var distance = (targetPos - transform.position).magnitude;
            distance = Mathf.Clamp(distance, 5, 20);
            var newGrenade = Instantiate(grenadePrefab);
            newGrenade.transform.position = leftHandBone.position;
            var grenadeRB = newGrenade.GetComponent<Rigidbody>();
            /*grenadeRB.AddForce(transform.forward * grenadeThrowForce * distance 
                + Vector3.up * grenadeThrowUpForce * distance);*/

            var duration = .2f * distance;

            newGrenade.transform.DOMoveX(hit.point.x, duration).SetEase(Ease.Linear);
            newGrenade.transform.DOMoveZ(hit.point.z, duration).SetEase(Ease.Linear);
            newGrenade.transform.DOMoveY(newGrenade.transform.position.y + 1.5f, duration*.5f).SetEase(Ease.OutQuad);
            newGrenade.transform.DOMoveY(0, duration * .5f).SetDelay(duration * .5f).SetEase(Ease.InQuad);

            grenadeRB.AddTorque(transform.right * grenadeTorque);
            newGrenade.StartGrenade(gameDirector);
            yield return new WaitForSeconds(.5f);
            isThrowingGrenade = false;
        }
    }

    private void CheckIfFellDown()
    {
        if (transform.position.y < -10f && gameDirector.gameState == GameState.GamePlay)
        {
            gameDirector.LevelFailed(0);
        }
    }
    

    private void SetShadowPositionAndScale()
    {
        if (Physics.Raycast(transform.position + Vector3.up * .1f, Vector3.down, out var hit, 10, shadowLayerMask)
            && gameDirector.gameState == GameState.GamePlay)
        {
            shadowSR.gameObject.SetActive(true);
            shadowSR.transform.position = hit.point + Vector3.up * .01f;
        }
        else
        {
            shadowSR.gameObject.SetActive(false);
        }
        
        var distance = (shadowSR.transform.position - transform.position).magnitude;

        shadowSR.transform.localScale = Vector3.one + distance * Vector3.one;

        shadowSR.color = new Color(0,0,0,1 - distance * .3f);
    }

    public void PlayAlternativeDieAnimation()
    {
        _playerAnimator.ChangeAnimationState("Die2");
    }
}
