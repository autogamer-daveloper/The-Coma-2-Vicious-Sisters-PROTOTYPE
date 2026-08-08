using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    [Tooltip ("Это поле отвечает за скорость персонажа")]
    public float _speed = 10f;
    [Tooltip ("Какой силы будет прыжок?")]
    public float _jumpForce = 10f;
}
