using UnityEngine;

public class PuertaScript : MonoBehaviour
{
    public SpriteRenderer sr;
    public Sprite puertaAbierta;
    void Update()
    {
        if (EnemigoScript.enemigosVivos == 0)
        {
            sr.sprite = puertaAbierta;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(EnemigoScript.enemigosVivos == 0 && collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("¡Ganaste!");
        }
    }
}
