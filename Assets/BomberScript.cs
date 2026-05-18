using UnityEngine;
using UnityEngine.Tilemaps;

public class BomberScript : MonoBehaviour
{
    public Sprite frente;
    public Sprite atras;
    public Sprite derecha;
    public Sprite izquierda;
    public SpriteRenderer sr;
    private float vel = 5f;
    
    public GameObject prefabBomba;
    public Grid grid;
    void Start()
    {
        sr.sprite = frente;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            sr.sprite = atras;
            transform.Translate(Vector2.up * vel * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            sr.sprite = frente;
            transform.Translate(Vector2.down * vel * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            sr.sprite = izquierda;
            transform.Translate(Vector2.left * vel * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            sr.sprite = derecha;
            transform.Translate(Vector2.right * vel * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            ColocarBomba();
        }
    }
    void ColocarBomba()
    {
        Vector3Int celda = grid.WorldToCell(transform.position);
        Vector3 posicionCentrada = grid.GetCellCenterWorld(celda);
        Instantiate(prefabBomba, posicionCentrada, Quaternion.identity);
    }
}
