using System;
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
    public enum SelectorType
    {
        None,
        Objects,
        Doors,
        Levels
    }

    [System.Serializable]
    public class CheatAction
    {
        [Tooltip("Categoría o nivel para agrupar (ej: Intro, PrimerNivel)")]
        public string category = "General";
        [Tooltip("Nombre del botón (ej: PiramideEnMano, AbrirPuerta)")]
        public string buttonName;

        [Header("Selector Desplegable (Opcional)")]
        [Tooltip("Elige si este botón lleva un selector de Objetos, Puertas o Niveles al lado")]
        public SelectorType selectorType = SelectorType.None;

        [Tooltip("Acción o método a ejecutar al hacer clic")]
        public UnityEvent onTrigger;

        [HideInInspector] public int selectedIndex = 0;
        [HideInInspector] public bool isDropdownOpen = false;
    }

    [Header("Settings")]
    public KeyCode legacyToggleKey = KeyCode.Tab;

#if ENABLE_INPUT_SYSTEM
    public Key newInputToggleKey = Key.Tab;
#endif

    public bool showCornerButton = true;

    [Header("Cheats List")]
    public List<CheatAction> cheats = new List<CheatAction>();

    private readonly ObjectsToPick[] allowedObjects = new ObjectsToPick[]
    {
        ObjectsToPick.Knife,
        ObjectsToPick.Canopo,
        ObjectsToPick.Heart,
        ObjectsToPick.Djed
    };

    private readonly Cheats.NumeroPuerta[] allowedDoors = new Cheats.NumeroPuerta[]
    {
        Cheats.NumeroPuerta.Puerta_2,
        Cheats.NumeroPuerta.Puerta_7,
        Cheats.NumeroPuerta.Puerta_9,
        Cheats.NumeroPuerta.Puerta_28,
        Cheats.NumeroPuerta.Salida
    };

    private readonly Cheats.NivelSpawn[] allowedLevels = new Cheats.NivelSpawn[]
    {
        Cheats.NivelSpawn.Intro,
        Cheats.NivelSpawn.Nivel_1,
        Cheats.NivelSpawn.Nivel_2,
        Cheats.NivelSpawn.Nivel_3,
        Cheats.NivelSpawn.Nivel_4
    };

    private bool isOpen = false;
    private Rect windowRect = new Rect(20, 45, 360, 480);
    private Vector2 scrollPosition;
    private string searchFilter = "";

    private Dictionary<string, bool> categoryFoldouts = new Dictionary<string, bool>();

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
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(legacyToggleKey))
            return true;
#endif
        return false;
    }

    public void ToggleWindow()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            previousLockMode = Cursor.lockState;
            previousCursorVisible = Cursor.visible;
            NewEventManager.TriggerPause(true);
        }
        else
        {
            foreach (var c in cheats) c.isDropdownOpen = false;
            NewEventManager.TriggerPause(false);
            StartCoroutine(RestoreCursorNextFrame());
        }
    }

    private IEnumerator RestoreCursorNextFrame()
    {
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
                    string[] options = GetOptionsForSelector(cheat.selectorType);

                    GUILayout.BeginHorizontal();
                    GUILayout.Space(16);

                    if (GUILayout.Button(cheat.buttonName, GUILayout.Height(28)))
                    {
                        ApplySelectorValueToCheats(cheat);
                        cheat.onTrigger?.Invoke();

                        GUIUtility.hotControl = 0;
                        GUI.FocusControl(null);
                        ToggleWindow();
                    }


                    if (cheat.selectorType != SelectorType.None && options != null && options.Length > 0)
                    {
                        cheat.selectedIndex = Mathf.Clamp(cheat.selectedIndex, 0, options.Length - 1);
                        string currentName = options[cheat.selectedIndex];

                        GUI.backgroundColor = new Color(1f, 0.92f, 0.65f);
                        if (GUILayout.Button(currentName + (cheat.isDropdownOpen ? " ▲" : " ▼"), GUILayout.Width(135), GUILayout.Height(28)))
                        {
                            cheat.isDropdownOpen = !cheat.isDropdownOpen;
                        }
                        GUI.backgroundColor = Color.white;
                    }

                    GUILayout.EndHorizontal();

                    if (cheat.selectorType != SelectorType.None && cheat.isDropdownOpen && options != null)
                    {
                        GUILayout.BeginVertical("box");
                        for (int i = 0; i < options.Length; i++)
                        {
                            GUI.backgroundColor = (i == cheat.selectedIndex) ? Color.green : Color.white;
                            if (GUILayout.Button(options[i], GUILayout.Height(22)))
                            {
                                cheat.selectedIndex = i;
                                cheat.isDropdownOpen = false;
                            }
                        }
                        GUI.backgroundColor = Color.white;
                        GUILayout.EndVertical();
                    }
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

    private string[] GetOptionsForSelector(SelectorType type)
    {
        switch (type)
        {
            case SelectorType.Objects:
                return allowedObjects.Select(o => o.ToString()).ToArray();
            case SelectorType.Doors:
                return allowedDoors.Select(d => d.ToString().Replace("Puerta_", "")).ToArray();
            case SelectorType.Levels:
                return allowedLevels.Select(l => l.ToString().Replace("_", " ")).ToArray();
            default:
                return null;
        }
    }

    private void ApplySelectorValueToCheats(CheatAction cheat)
    {
        if (cheat.selectorType == SelectorType.None || cheat.onTrigger == null) return;

        for (int i = 0; i < cheat.onTrigger.GetPersistentEventCount(); i++)
        {
            if (cheat.onTrigger.GetPersistentTarget(i) is Cheats targetCheats)
            {
                if (cheat.selectorType == SelectorType.Objects)
                {
                    targetCheats.objetoSeleccionadoEnDebug = allowedObjects[cheat.selectedIndex];
                }
                else if (cheat.selectorType == SelectorType.Doors)
                {
                    targetCheats.puertaSeleccionadaEnDebug = allowedDoors[cheat.selectedIndex];
                }
                else if (cheat.selectorType == SelectorType.Levels)
                {
                    targetCheats.nivelSeleccionadoEnDebug = allowedLevels[cheat.selectedIndex];
                }
                break;
            }
        }
    }
#endif
}
