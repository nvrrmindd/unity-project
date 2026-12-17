using UnityEngine;

namespace Echoes
{
    /// <summary>
    /// Время от времени запускает анимацию мерцания лампы через Animator (триггер "Flicker").
    /// Чем дальше по сюжету, тем чаще мерцает (интервал задаёт RoomVisuals).
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class LampFlicker : MonoBehaviour
    {
        private static readonly int FlickerTrigger = Animator.StringToHash("Flicker");

        [SerializeField] private Vector2 intervalRange = new Vector2(5f, 10f);

        private Animator animator;
        private float timer;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            ScheduleNext();
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;

            animator.SetTrigger(FlickerTrigger);
            ScheduleNext();
        }

        public void SetInterval(float min, float max)
        {
            intervalRange = new Vector2(min, max);
            ScheduleNext();
        }

        private void ScheduleNext()
        {
            timer = Random.Range(intervalRange.x, intervalRange.y);
        }
    }
}
