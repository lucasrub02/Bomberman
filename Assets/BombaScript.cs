using UnityEngine;
using UnityEngine.Tilemaps;

public class BombaScript : MonoBehaviour
{
    private float tExplosion = 3f; //damos 3 segundos entre que se pone la bomba y explota
    private int rango = 3;// fijamos el rango de la explosión.
    private float timer;
    public Grid grid;
    public Tilemap tilemapPared;
    public Tilemap tilemapObstaculo;
    public TileBase tileBeamH;
    public TileBase tileBeamV;
    public Tilemap tilemapExplosion;
    private float timerImag;
    private float tImag = 0.5f;
    private bool exploto = false;
    
    void Start()
    {
        timer = tExplosion;
        tilemapObstaculo = GameObject.Find("TilemapObstaculo").GetComponent<Tilemap>();
        tilemapPared = GameObject.Find("TilemapPared").GetComponent<Tilemap>();
        tilemapExplosion = GameObject.Find("TilemapExplosion").GetComponent<Tilemap>();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f && !exploto)
        {
            Explotar(Vector2.up);
            Explotar(Vector2.down);
            Explotar(Vector2.left);
            Explotar(Vector2.right);
            timerImag = tImag;
            exploto = true;          
        }
        if (exploto)
        {
            timerImag -= Time.deltaTime;
        }
        if (timerImag <= 0f && exploto)
        {
            tilemapExplosion.ClearAllTiles();
            Destroy(gameObject);
        }
    }

    void Explotar(Vector2 dir)
    {
        Vector3Int celdaBomba = grid.WorldToCell(transform.position);

        for (int i = 0; i <= rango; i++)
        {
            Vector3Int celdaVerif = celdaBomba + new Vector3Int((int)dir.x * i, (int)dir.y * i, 0);

            if (tilemapPared.GetTile(celdaVerif) != null)
            {
                break;
            }

            if (tilemapObstaculo.GetTile(celdaVerif) != null)
            {
                tilemapObstaculo.SetTile(celdaVerif, null);
                tilemapObstaculo.RefreshAllTiles();//para evitar bugs
                break;
            }
            
            if ((dir == Vector2.up || dir == Vector2.down) && i!=0)
            {
                tilemapExplosion.SetTile(celdaVerif, tileBeamV);
            }
            else if(i != 0)
            {
                tilemapExplosion.SetTile(celdaVerif, tileBeamH);
            }
            
            Collider2D golpeado = Physics2D.OverlapPoint(grid.GetCellCenterWorld(celdaVerif));

            if (golpeado != null)
            {
                if (golpeado.CompareTag("Player"))
                {
                    Destroy(golpeado.gameObject);
                }
                else if (golpeado.CompareTag("Enemigo"))
                {
                    EnemigoScript.enemigosVivos--;
                    Debug.Log(EnemigoScript.enemigosVivos);
                    Destroy(golpeado.gameObject);
                }
            }

        }
    }
}



