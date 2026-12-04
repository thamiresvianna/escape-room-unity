using System.Collections;
using UnityEngine;

public class LuzPiscando : MonoBehaviour
{
    public float intensidadeNormal = 1.2f;
    public float intervaloMin = 4f;
    public float intervaloMax = 12f;

    Light luz;

    void Start()
    {
        luz = GetComponent<Light>();
        StartCoroutine(Piscar());
    }

    IEnumerator Piscar()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(intervaloMin, intervaloMax));

            int vezes = Random.Range(2, 5);
            for(int i=0; i < vezes; i++)
            {
                luz.intensity = Random.Range(0.1f, 0.5f);
                yield return new WaitForSeconds(Random.Range(0.04f, 0.12f));
                luz.intensity = intensidadeNormal;
                yield return new WaitForSeconds(Random.Range(0.04f, 0.12f));
            }
        }
    }
}
