using UnityEngine;
using TMPro;
using System.Collections;

public class Delivery : MonoBehaviour
{
    bool hasPackage;
    [SerializeField] float delay = 1f;
    [SerializeField] TMP_Text successText;

    void Start()
    {
        successText.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Package") && !hasPackage)
        {
            Debug.Log("Pickup package");
            hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, delay);
        }

        if (collision.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("Here your package");
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();

            successText.gameObject.SetActive(true);
            StartCoroutine(HideSuccessTextAfterDelay(1f));

            Destroy(collision.gameObject);
        }
    }
    
    IEnumerator HideSuccessTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        successText.gameObject.SetActive(false);
    }
}
