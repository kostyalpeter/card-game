using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Animations : MonoBehaviour
{
    public GameObject Player;
    public GameObject Shieldd;
    public static bool damage;
    bool enemyTurnStarted;

    void Update()
    {
        if (Anim.CanHit)
        {
            if (gameObject.GetComponent<Animator>() != null)
            {
                Anim.CanHit = false;
                gameObject.GetComponent<Animator>().SetTrigger("Damage");
                damage = true;
                StartCoroutine(Wait3());
                NonAttacks.Watered = false;
                NonAttacks.Oiled = false;
                NonAttacks.DamageBoosted = false;
                NonAttacks.LessDamaged = false;
            }
        }

        if (!DoubleClick.Countdown)
        {
            enemyTurnStarted = false;
        }
        else if (DoubleClick.CardPlays == 0 && !enemyTurnStarted)
        {
            enemyTurnStarted = true;
            StartCoroutine(Wait());
        }
    }

    void OnDisable()
    {
        enemyTurnStarted = false;
        damage = false;
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(3f);
        if (gameObject.GetComponent<Animator>() != null)
        {
            if (DoubleClick.CardPlays == 0 && Damaging.EnemyHp > 0)
            {
                gameObject.GetComponent<Animator>().SetTrigger("Shoot");
                Damaging.Asd = false;
                Damaging.Enemy = false;
            }
        }
    }

    public IEnumerator Wait3()
    {
        yield return new WaitForSeconds(0.5f);
        damage = false;
    }

    public void PlayerAnim()
    {
        if (NonAttacks.Shield)
        {
            gameObject.GetComponent<Audio>().ShieldHitt();
        }
        else if (Player != null && DoubleClick.CardPlays == 0)
        {
            Player.GetComponent<Animator>().SetTrigger("Damage");
            Damaging.Hit = true;
            Debug.Log($"[DMG] {name} megütötte a játékost, t={UnityEngine.Time.time:F2}", this);
        }

        if (DoubleClick.CardPlays == 0)
        {
            DoubleClick.Countdown = false;
            DoubleClick.CardPlays = DoubleClick.Amount;
        }
    }

    public void Shield()
    {
        DoubleClick.Countdown = false;
        DoubleClick.CardPlays = DoubleClick.Amount;
        StartCoroutine(Wait2());
        Shieldd.SetActive(false);
    }

    IEnumerator Wait2()
    {
        yield return new WaitForSeconds(0.1f);
        NonAttacks.Shield = false;
    }
}
