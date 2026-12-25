using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider))]
public class HubPortal : MonoBehaviour
{
    [SerializeField] private StageData destination;
    [SerializeField] private Text notice;
    [SerializeField] private RectTransform pointer;
    [Tooltip("{0} 현재 스테이지 이름")]
    [SerializeField] private string clearFormat = "{0} 클리어  ·  중앙 포탈로 이동";
    [SerializeField] private string enterText = "[E] 허브 입장";

    private InputReader _input;
    private Transform _view;
    private bool _near;

    public void Open(InputReader input, Transform view)
    {
        _input = input;
        _view = view;
        _input.OnInteractPressed += Interact;
        SetNear(false);
    }

    private void OnDisable()
    {
        if (_input != null) _input.OnInteractPressed -= Interact;
    }

    private void LateUpdate()
    {
        if (_near || _view == null) return;
        // 화면 밖에서도 이동 키와 같은 방향을 가리킨다.
        Vector3 delta = transform.position - _input.transform.position;
        float yaw = Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg;
        pointer.localRotation = Quaternion.Euler(0f, 0f, _view.eulerAngles.y - yaw);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == _input.gameObject) SetNear(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == _input.gameObject) SetNear(false);
    }

    private void SetNear(bool near)
    {
        _near = near;
        notice.text = near ? enterText : string.Format(clearFormat, GameCore.Instance.Stage.displayName);
        pointer.gameObject.SetActive(!near);
    }

    private void Interact()
    {
        if (!_near || GameManager.Instance.CurrentState != GameState.Playing) return;

        gameObject.SetActive(false);
        GameCore.Instance.Travel(destination);
    }
}
