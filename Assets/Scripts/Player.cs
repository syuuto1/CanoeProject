using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{ 
    [SerializeField] private float forwardForce; //前進力
    [SerializeField] private float turnForce;    //回転力
    [SerializeField] private float rotateDamp;   //回転減衰

    [SerializeField] private Transform camera; 
    [SerializeField] private float cameraSmooth; //カメラ追従の滑らかさ
    private Vector3 cameraOffset;                 //カメラの初期オフセット

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //カメラのオフセットを最初の位置から計算
        if (camera != null)
        {
            cameraOffset = camera.position - transform.position;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
            PaddleLeft();

        if (Input.GetKeyDown(KeyCode.D))
            PaddleRight();

        //回転の減衰
        rb.angularVelocity *= Mathf.Exp(-rotateDamp * Time.deltaTime);
    }

    void LateUpdate()
    {
        //カメラの追尾
        Vector3 desiredPos = transform.position + cameraOffset;
        camera.position = Vector3.Lerp(camera.position, desiredPos, cameraSmooth * Time.deltaTime);
    }
    //左
    void PaddleLeft()
    {
        rb.AddForce(transform.up * forwardForce, ForceMode2D.Impulse); //前方向に加算
        rb.AddTorque(-turnForce, ForceMode2D.Impulse);                 //左方向に回転
    }
    //右
    void PaddleRight()
    {
        rb.AddForce(transform.up * forwardForce, ForceMode2D.Impulse);//前方向に加算
        rb.AddTorque(turnForce, ForceMode2D.Impulse);                 //左方向に回転
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall"))
        {
            Debug.Log("Game Over!");
            GameManager.isClear = false;
            SceneManager.LoadScene("ResultScene");
        }
        else if (collision.CompareTag("Goal"))
        {
            Debug.Log("Goal");
            GameManager.isClear = true;
            SceneManager.LoadScene("ResultScene");
        }
    }
}
