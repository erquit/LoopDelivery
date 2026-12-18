using System.Collections.Generic;
using UnityEngine;

// Lives on the persistent player. A rewind keeps knowledge and clears borrowed equipment.
public sealed class CourierMemory : MonoBehaviour
{
    public int Morning { get; private set; }
    public bool ReactedToReset { get; private set; }
    public bool KnowsBakeryFire { get; private set; }
    public bool HasBoard { get; private set; }
    public bool BoardReturnedToday { get; private set; }
    public bool CanBorrowBoard => knowsBoardDescription && !HasBoard && !BoardReturnedToday;

    private bool knowsBoardDescription;
    private readonly Dictionary<(DialogueDataSO dialogue, int lineIndex), int> firstMorningHeard = new();

    public bool HeardOnEarlierMorning(DialogueDataSO dialogue, int lineIndex) =>
        firstMorningHeard.TryGetValue((dialogue, lineIndex), out int morningHeard) && morningHeard < Morning;

    public void RememberDialogueLine(DialogueDataSO dialogue, int lineIndex) =>
        firstMorningHeard.TryAdd((dialogue, lineIndex), Morning);

    public void LearnBoardDescription() => knowsBoardDescription = true;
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

    public void PutBoardBack()
    {
        HasBoard = false;
        BoardReturnedToday = false;
    }

    public void BeginNewMorning()
    {
        Morning++;
        PutBoardBack();
    }
}
