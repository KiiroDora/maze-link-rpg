using System.Collections;
using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    public void OnPlayerAttack()
    {
        StartCoroutine(PlayerAttack()); // attack
    }

    public void OnPlayerSkill()
    {
        StartCoroutine(PlayerSkill()); // open skill menu
    }

    public void OnPlayerItem()
    {
        StartCoroutine(PlayerItem()); // open item menu
    }

    public void OnPlayerRun()
    {
        StartCoroutine(PlayerRun()); // end battle
    }


    public IEnumerator PlayerAttack()
    {
        yield return null;
    }

    public IEnumerator PlayerSkill()
    {
        yield return null;
    }

    public IEnumerator PlayerItem()
    {
        yield return null;
    }

    public IEnumerator PlayerRun()
    {
        yield return null;
    }
}
