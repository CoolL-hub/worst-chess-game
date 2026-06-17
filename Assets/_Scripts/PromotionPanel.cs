using UnityEngine;
using System.Threading.Tasks;

public class PromotionPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelVisual;

    private TaskCompletionSource<BoardCellEnum> tcs;

    private void Awake()
    {
        panelVisual.SetActive(false);
    }

    public async Task<BoardCellEnum> ShowAsync()
    {
        panelVisual.SetActive(true);

        BoardManager.Instance.DisableEvents();

        tcs = new TaskCompletionSource<BoardCellEnum>();

        return await tcs.Task;
    }

    public void SelectQueen()
    {
        Complete(BoardCellEnum.Queen);
    }

    public void SelectRook()
    {
        Complete(BoardCellEnum.Rook);
    }

    public void SelectBishop()
    {
        Complete(BoardCellEnum.Bishop);
    }

    public void SelectKnight()
    {
        Complete(BoardCellEnum.Knight);
    }

    private void Complete(BoardCellEnum piece)
    {
        panelVisual.SetActive(false);

        BoardManager.Instance.EnableEvents();

        tcs.TrySetResult(piece);
    }
}