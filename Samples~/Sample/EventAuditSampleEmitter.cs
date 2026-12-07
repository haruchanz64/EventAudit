using UnityEngine;
using UnityEngine.Events;

namespace EventAudit.Samples.SampleScene
{
    /// <summary>
    /// Sample scene emitter configured with a valid listener, a deliberately broken/missing-method listener,
    /// and an unused event so you can immediately scan and clean up this scene in EventAudit.
    /// </summary>
    public sealed class EventAuditSampleEmitter : MonoBehaviour
    {
        [Header("Configured for EventAudit Demo")]
        public UnityEvent onInteracted = new UnityEvent();
        public UnityEvent<int> onDamaged = new UnityEvent<int>();
        public UnityEvent<string> onQuestUpdated = new UnityEvent<string>();

        private string _lastLog = "Open Tools > EventAudit to scan this scene for valid, broken, and unused listeners.";

        public void LogInteraction()
        {
            _lastLog = $"[{name}] Valid interaction callback invoked.";
            Debug.Log(_lastLog);
        }

        public void LogDamage(int amount)
        {
            _lastLog = $"[{name}] Took {amount} damage.";
            Debug.Log(_lastLog);
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16f, 16f, 430f, 175f), "EventAudit Sample Scene", GUI.skin.window);
            GUILayout.Label("This scene contains:\n• 1 valid listener (onInteracted -> LogInteraction)\n• 1 broken listener (onDamaged -> MissingMethod)\n• 1 unused event (onQuestUpdated)");
            GUILayout.Space(6f);
            if (GUILayout.Button("Invoke onInteracted"))
            {
                onInteracted?.Invoke();
            }
            GUILayout.Label(_lastLog);
            GUILayout.EndArea();
        }
    }
}
