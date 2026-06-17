using System;
using Unity.VisualScripting;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public Vector2Int indexes;
    public bool isTileSelected = false;
    private GameObject _chessPieceGO;
    private SpriteRenderer sr;
    [SerializeField] private GameObject backgroundLayer;

    void Start()
    {
        sr = backgroundLayer.GetComponent<SpriteRenderer>();
        
        Color c = sr.color;
        c.a = 0.0f;
        sr.color = c;

        sr.color = c;
    }

    void FixedUpdate()
    {
        if( !sr ) return;

        Color c = sr.color;
        c.a = 0.0f;
        
        sr.color = isTileSelected ? new Color32(125, 170, 203, 255) : c;
    }

    public GameObject GetChessPiece()
    {
        return _chessPieceGO;
    }
    public void SetChessPiece(GameObject chessPieceGO)
    {
        _chessPieceGO = chessPieceGO;
    }
}
