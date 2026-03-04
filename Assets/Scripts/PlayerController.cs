using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator anim;

    // 1. Dùng StringToHash để tạo ID (số nguyên) thay cho chuỗi (String)
    private readonly int speedHash = Animator.StringToHash("Speed");
    private readonly int attackHash = Animator.StringToHash("Attack");

    // Biến lưu trữ giá trị cũ để kiểm tra
    private float lastSpeed = -1f;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float moveInput = Mathf.Abs(Input.GetAxisRaw("Horizontal"));
        
        // 2. Chỉ gọi SetFloat khi giá trị thực sự thay đổi (tránh gọi dư thừa mỗi frame)
        // Dùng sai số nhỏ (0.01f) để so sánh float cho an toàn
        if (Mathf.Abs(lastSpeed - moveInput) > 0.01f) 
        {
            anim.SetFloat(speedHash, moveInput); // Dùng biến Hash thay vì "Speed"
            lastSpeed = moveInput; // Cập nhật lại bộ nhớ tạm
        }

        // Trigger bản chất đã tự tối ưu nên ta dùng Hash luôn
        if (Input.GetMouseButtonDown(0))
        {
            anim.SetTrigger(attackHash);
        }
    }

    // // Hàm này phải là public để Animation Event có thể nhìn thấy
    // public void SelfDestruct()
    // {
    //     // Lệnh Destroy sẽ xóa sổ hoàn toàn GameObject Player khỏi bộ nhớ game.
    //     // Vì FX đang là con của Player, nó cũng sẽ bị "bay màu" theo luôn!
    //     Destroy(gameObject);
    // }
}