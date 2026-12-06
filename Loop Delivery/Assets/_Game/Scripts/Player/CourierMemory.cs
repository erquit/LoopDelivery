using UnityEngine;

// Lives on the persistent player. A rewind keeps knowledge and clears borrowed equipment.
public sealed class CourierMemory : MonoBehaviour
{
    public int Morning { get; private set; }
    public bool ReactedToReset { get; private set; }
    public bool KnowsBakeryFire { get; private set; }
    public bool HasBoard { get; private set; }
    public bool BoardReturnedToday { get; private set; }
    public bool CanBorrowBoard => boardLearnedOn < Morning && !HasBoard && !BoardReturnedToday;

    private int boardLearnedOn = int.MaxValue;

    public void LearnBoardDescription() => boardLearnedOn = Mathf.Min(boardLearnedOn, Morning);
    public void LearnBakeryFire() => KnowsBakeryFire = true;
    public void MarkResetReaction() => ReactedToReset = true;

    public void BorrowBoard()
    {
        if (CanBorrowBoard) HasBoard = true;
    }

    public void ReturnBoard()
    {
        if (!HasBoard) return;
        HasBoard = false;
        BoardReturnedToday = true;
    }

    public void BeginNewMorning()
    {
        Morning++;
        HasBoard = false;
        BoardReturnedToday = false;
    }
}
