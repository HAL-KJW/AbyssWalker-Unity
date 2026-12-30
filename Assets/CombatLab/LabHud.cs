using UnityEngine;
using UnityEngine.UI;

namespace CombatLab
{
    public sealed class LabHud : MonoBehaviour
    {
        [SerializeField] private LabPlayer player;
        [SerializeField] private Image[] gauges;
        [SerializeField] private Text state, aim, hint;
        [SerializeField] private Text[] keys;
        [SerializeField] private Color ready, charging, muted, active;
        [SerializeField, Min(0)] private float flash = .24f;
        private double[] until;
        private bool pad;

        private void Awake() => until = new double[keys.Length];
        private void OnEnable() => player.Accepted += Show;
        private void OnDisable() => player.Accepted -= Show;

        private void Show(Command command)
        {
            if (command == Command.Restart) System.Array.Clear(until, 0, until.Length);
            else until[(int)command - 1] = player.Controls.Clock + flash;
        }

        private void LateUpdate()
        {
            var input = player.Controls;
            if (pad != input.Pad)
            {
                pad = input.Pad;
                hint.text = pad ? "L 이동     R 조준     START 재시작" : "WASD 이동     마우스 조준     F2 재시작";
                keys[0].text = pad ? "RT  총" : "좌클릭  총";
                keys[1].text = pad ? "LT  근접" : "우클릭  근접";
                keys[2].text = pad ? "RB  연계" : "Q  연계";
                keys[3].text = pad ? "LB  회피" : "Space  회피";
                keys[4].text = pad ? "X  장전" : "R  장전";
            }
            for (int i = 0; i < keys.Length; i++)
                keys[i].color = input.Clock < until[i] || (i == 0 && input.Held) ? active : muted;
            for (int i = 0; i < gauges.Length; i++)
            {
                bool full = i < player.Charges;
                gauges[i].fillAmount = full ? 1 : i == player.Charges ? player.Refill : 0;
                gauges[i].color = full ? ready : charging;
            }
            state.text = player.Invulnerable ? "무적" : player.Dodging ? "회피" :
                player.Charges < gauges.Length ? "충전" : "준비";
            state.color = player.Invulnerable ? active : ready;
            aim.text = player.Aim.Target ? player.Aim.Target.Label : pad ? "방향 조준" : "자유 조준";
            aim.color = player.Aim.Target ? active : muted;
        }
    }
}
