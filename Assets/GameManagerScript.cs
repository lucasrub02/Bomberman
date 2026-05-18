using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class GameManagerScript : MonoBehaviour
{
    public Tilemap tilemapObstaculo;
    public Grid grid;
    public GameObject puertaPrefab;
    void Start()
    {
        tilemapObstaculo = GameObject.Find("TilemapObstaculo").GetComponent<Tilemap>();
        InstanciarPuerta();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }
    }

    public void Restart()
    {
        EnemigoScript.enemigosVivos = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void YouWin()
    {
        Debug.Log("¡GANASTE!");
    }

    void InstanciarPuerta()
    {
        BoundsInt limites = tilemapObstaculo.cellBounds;
        bool noEncontro = true;
        int intento = 0;
        while (noEncontro && intento < 50)
        {
            intento++;
            int x = Random.Range(limites.xMin, limites.xMax);
            int y = Random.Range(limites.yMin, limites.yMax);

            Vector3Int posCelda = new Vector3Int(x, y, 0);

            if (tilemapObstaculo.HasTile(posCelda))
            {
                noEncontro = false;
                Vector3 posicionCentrada = grid.GetCellCenterWorld(posCelda);
                Instantiate(puertaPrefab, posicionCentrada, Quaternion.identity);
            }
        }
    }
}


