using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MonsterLogic : MonoBehaviour
{
    // Поле с ссылкой на игрока и скорость
    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 5f;

    // Поле со значением урона
    [Range(1, 99)]
    [SerializeField] private int damage = 40;

    private MonsterSystem monsterSystem;

    // Ссылка на физику 2д
    private Rigidbody2D rb;

    // Что происходит на старте
    private void Start() { rb = GetComponent<Rigidbody2D>(); }

    // Каждый тик физики
    private void FixedUpdate()
    {
        // Если игрока не существует, не делаем ничего
        if (player == null) return;

        // Происходит поворот объекта в зависимости от направления к игроку (Налево или направо)
        float directionX = player.position.x - transform.position.x;
        Vector3 scale = transform.localScale;
        scale.x = directionX > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;

        // Вычисление направление движения
        float moveDirection = Mathf.Sign(directionX);
        // Передвижение
        rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);
    }

    // Метод, при вызове которого собирает ссылку на игрока (При вызове метода нужно будет указать игрока)
    internal void GetPlayerTransform(Transform playerTransform) { player = playerTransform; }

    internal void DestroyYourself()
    {
        monsterSystem.DestroyMonster();
    }

    internal void ConnectMonsterSystem(MonsterSystem system)
    {
        monsterSystem = system;
    }

    internal int GetDamage()
    {
        return damage;
    }
}
