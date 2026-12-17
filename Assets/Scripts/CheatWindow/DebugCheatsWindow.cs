using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DebugCheatsWindow : MonoBehaviour
{
    [System.Serializable]
    public class CheatAction
    {
        [Tooltip("Categoría o nivel para agrupar (ej: Intro, PrimerNivel)")]
        public string category = "General";
        [Tooltip("Nombre del botón (ej: PiramideEnMano, AbrirPuerta)")]
        public string buttonName;
        [Tooltip("Acción o método a ejecutar al hacer clic")]
        public UnityEvent onTrigger;
    }

    [Header("Settings")]
    [Tooltip("Tecla para el Input Manager clásico")]
    public KeyCode legacyToggleKey = KeyCode.Tab;

#if ENABLE_INPUT_SYSTEM
    [Tooltip("Tecla para el New Input System")]
    public Key newInputToggleKey = Key.Tab;
#endif

    [Tooltip("Muestra un botón discreto en la esquina superior izquierda para abrir sin teclado")]
    public bool showCornerButton = true;

    [Header("Cheats List")]
    public List<CheatAction> cheats = new List<CheatAction>();

    private bool isOpen = false;
    private Rect windowRect = new Rect(20, 45, 320, 480);
    private Vector2 scrollPosition;
    private string searchFilter = "";

    private Dictionary<string, bool> categoryFoldouts = new Dictionary<string, bool>();

    // Guardamos cómo estaba el cursor antes de abrir los cheats (por si estabas en un puzzle)
    private CursorLockMode previousLockMode = CursorLockMode.Locked;
    private bool previousCursorVisible = false;

    private void Update()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (WasToggleKeyPressed())
        {
            ToggleWindow();
        }
#endif
    }

    private bool WasToggleKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current[newInputToggleKey].wasPressedThisFrame)
        {
            return true;
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(legacyToggleKey))
        {
            return true;
        }
#endif
        return false;
    }

    public void ToggleWindow()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            // Guardamos el estado exacto del cursor antes de abrir
            previousLockMode = Cursor.lockState;
            previousCursorVisible = Cursor.visible;

            NewEventManager.TriggerPause(true);
        }
        else
        {
            NewEventManager.TriggerPause(false);
            StartCoroutine(RestoreCursorNextFrame());
        }
    }

    private IEnumerator RestoreCursorNextFrame()
    {
        // Esperamos al final del frame para que OnGUI no pise el bloqueo del cursor
        yield return new WaitForEndOfFrame();

        if (!isOpen)
        {
            Cursor.lockState = previousLockMode;
            Cursor.visible = previousCursorVisible;
        }
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private void OnGUI()
    {
        if (showCornerButton)
        {
            if (GUI.Button(new Rect(10, 10, 95, 24), isOpen ? "Cerrar Cheats" : "Cheats [Tab]"))
            {
                GUIUtility.hotControl = 0;
                GUI.FocusControl(null);
                ToggleWindow();
            }
        }

        if (!isOpen) return;

        windowRect = GUI.Window(999, windowRect, DrawCheatWindow, "Debug Cheats");
    }

    private void DrawCheatWindow(int windowID)
    {
        GUILayout.Space(5);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Buscar:", GUILayout.Width(50));
        searchFilter = GUILayout.TextField(searchFilter);
        if (!string.IsNullOrEmpty(searchFilter) && GUILayout.Button("X", GUILayout.Width(22)))
        {
            searchFilter = "";
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8);

        scrollPosition = GUILayout.BeginScrollView(scrollPosition);

        var groupedCheats = cheats
            .Where(c => string.IsNullOrEmpty(searchFilter) || 
                        c.buttonName.ToLower().Contains(searchFilter.ToLower()) ||
                        c.category.ToLower().Contains(searchFilter.ToLower()))
            .GroupBy(c => string.IsNullOrWhiteSpace(c.category) ? "General" : c.category);

        foreach (var group in groupedCheats)
        {
            string catName = group.Key;

            if (!categoryFoldouts.ContainsKey(catName))
                categoryFoldouts[catName] = true;

            bool isExpanded = !string.IsNullOrEmpty(searchFilter) || categoryFoldouts[catName];
            string arrow = isExpanded ? "▼ " : "▶ ";

            GUI.backgroundColor = new Color(0.75f, 0.85f, 1f);
            if (GUILayout.Button(arrow + catName, GUILayout.Height(26)))
            {
                categoryFoldouts[catName] = !categoryFoldouts[catName];
            }
            GUI.backgroundColor = Color.white;

            if (isExpanded)
            {
                foreach (var cheat in group)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Space(16);
                    if (GUILayout.Button(cheat.buttonName, GUILayout.Height(28)))
                    {
                        cheat.onTrigger?.Invoke();
                    }
                    GUILayout.EndHorizontal();
                }
                GUILayout.Space(6);
            }
        }

        GUILayout.EndScrollView();

        GUILayout.Space(5);
        if (GUILayout.Button("Cerrar", GUILayout.Height(26)))
        {
            GUIUtility.hotControl = 0;
            GUI.FocusControl(null);
            ToggleWindow();
        }

        GUI.DragWindow(new Rect(0, 0, 10000, 25));
    }
#endif
}
