using UnityEngine;

public class EnemigoScript : MonoBehaviour
{
    public Grid grid;
    public SpriteRenderer sr;
    public Sprite[] spriteDirecciones; // orden: atras, frente, izquierda, derecha
    private float vel = 1f;
    private Vector2 dir;
    private Vector2[] direcciones = {Vector2.up, Vector2.down, Vector2.left, Vector2.right};
    public static int enemigosVivos = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemigosVivos++;
        NuevaDir();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(dir * vel * Time.deltaTime);  
    }
    void OnCollisionEnter2D(Collision2D collision){
            if(collision.gameObject.CompareTag("Pared") || collision.gameObject.CompareTag("Obstaculo"))
            {
                NuevaDir();
            }
            if(collision.gameObject.CompareTag("Player"))
            {
                Destroy(collision.gameObject);
            }
        }
    void NuevaDir()
    {
        int indice = Random.Range(0,4);
        dir = direcciones[indice];
        sr.sprite = spriteDirecciones[indice];
        AlinearConGrilla();
    }
    void AlinearConGrilla()
    {
        Vector3Int posCelda = grid.WorldToCell(transform.position);
        Vector3 centroCelda = grid.GetCellCenterWorld(posCelda);
        transform.position = centroCelda;
    }
}
