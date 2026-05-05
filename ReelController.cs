using System.Collections;
using UnityEngine;

public class ReelController : MonoBehaviour
{
    public Transform[] symbols;
    public float spinSpeed = 10f;
    public bool isSpinning = false;

    public int finalSymbol;

    public void StartSpin()
    {
        StartCoroutine(Spin());
    }

    IEnumerator Spin()
    {
        isSpinning = true;

        float spinTime = Random.Range(1.5f, 3f);

        float timer = 0f;

        while (timer < spinTime)
        {
            transform.Translate(Vector3.down * spinSpeed * Time.deltaTime);

            if (transform.position.y <= -5f)
            {
                transform.position = new Vector3(transform.position.x, 5f, 0f);
            }

            timer += Time.deltaTime;
            yield return null;
        }

        finalSymbol = RNGManager.Instance.GetRandomSymbol(symbols.Length);

        isSpinning = false;
    }
}