using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "Bingo_Combos", menuName = "Scriptable Objects/Bingo_Combos")]
public class Bingo_Combos : ScriptableObject
{
    public List<Utilitis> horizontal_Bingo;

    public List<Utilitis> vertical_Bingo;

    public List<Utilitis> diagonal_Bingo;

}
