#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
public sealed class EnchantmentCreatorTester : EditorWindow
{
    private const int GridSize = 8;
    private const string StatsFolder = "Assets/Resources/Stats";
    private Stat[] availableStats = Array.Empty<Stat>();
    private string[] statOptions = { "None" };
    private readonly Dictionary<Vector2Int, EnchantmentComponent> grid =
        new Dictionary<Vector2Int, EnchantmentComponent>();
    private readonly List<ScriptableObject> temporaryObjects = new List<ScriptableObject>();
    private Vector2Int selected = new Vector2Int(0, 0);
    private Vector2 scroll;
    private float maxSize1 = 10f;
    private string output = "Select an empty cell and add a component.";
    private MessageType resultType = MessageType.Info;

    [MenuItem("Tools/Enchantment Tester")]
    private static void Open()
    {
        GetWindow<EnchantmentCreatorTester>("Enchantment Tester").minSize = new Vector2(530, 450);
    }

    private void OnEnable()
    {
        RefreshStatAssets();
        EditorApplication.projectChanged += RefreshStatAssets;
    }

    private void RefreshStatAssets()
    {
        availableStats = AssetDatabase.IsValidFolder(StatsFolder)
            ? AssetDatabase.FindAssets("t:Stat", new[] { StatsFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(path => AssetDatabase.LoadAssetAtPath<Stat>(path))
                .Where(stat => stat != null)
                .OrderBy(stat => AssetDatabase.GetAssetPath(stat), StringComparer.OrdinalIgnoreCase)
                .ToArray()
            : Array.Empty<Stat>();
        statOptions = new[] { "None" }.Concat(availableStats.Select(stat =>
            AssetDatabase.GetAssetPath(stat).Substring(StatsFolder.Length + 1))).ToArray();
        InvalidateResult();
        Repaint();
    }

    private void OnGUI()
    {
        scroll = EditorGUILayout.BeginScrollView(scroll);
        EditorGUILayout.LabelField("Enchantment Tester", EditorStyles.boldLabel);
        EditorGUI.BeginChangeCheck();
        maxSize1 = EditorGUILayout.FloatField("Maximum total size", maxSize1);
        if (EditorGUI.EndChangeCheck()) InvalidateResult();
        EditorGUILayout.LabelField("Current total size", grid.Values.Sum(c => (float)c.Size).ToString("0.###"));
        EditorGUILayout.LabelField("Click a cell to select it. X increases right; Y increases down.", EditorStyles.wordWrappedMiniLabel);

        const float cellWidth = 58f;
        const float cellHeight = 38f;
        for (int y = 0; y < GridSize; y++)
        {
            EditorGUILayout.BeginHorizontal();
            for (int x = 0; x < GridSize; x++)
            {
                var position = new Vector2Int(x, y);
                grid.TryGetValue(position, out var component);
                Color old = GUI.backgroundColor;
                if (position == selected) GUI.backgroundColor = new Color(.55f, .8f, 1f);
                else if (component is CoreComponent) GUI.backgroundColor = new Color(.95f, .78f, .35f);
                else if (component != null) GUI.backgroundColor = new Color(.55f, .85f, .62f);
                string label = component == null ? "+" : ShortName(component.GetType());
                if (GUILayout.Button(new GUIContent(label, component == null ?
    position.ToString() : component.GetType().Name + " " + position),
    GUILayout.Width(cellWidth), GUILayout.Height(cellHeight)))
{
    if (selected != position)
    {
        GUI.FocusControl(null);
        GUIUtility.keyboardControl = 0;
        EditorGUIUtility.editingTextField = false;

        selected = position;

        Repaint();
        GUIUtility.ExitGUI();
    }
}
                GUI.backgroundColor = old;
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Selected cell: ({selected.x}, {selected.y})", EditorStyles.boldLabel);
        if (grid.TryGetValue(selected, out var selectedComponent))
        {
            EditorGUILayout.LabelField(selectedComponent.GetType().Name, EditorStyles.boldLabel);
            DrawFields(selectedComponent, 0);
            if (GUILayout.Button("Remove selected component"))
            {
                grid.Remove(selected);
                InvalidateResult();
            }
        }
        else if (GUILayout.Button("Add component to selected cell"))
        {
            Vector2Int target = selected;
            ShowTypeMenu(typeof(EnchantmentComponent), type =>
            {
                try
                {
                    var component = (EnchantmentComponent)CreateTemporary(type);
                    SetCoordinate(component, "X", target.x);
                    SetCoordinate(component, "Y", target.y);
                    if (component.AdjacentComponents == null)
                        SetCoordinateOrField(component, "AdjacentComponents", new List<EnchantmentComponent>());
                    grid[target] = component;
                    InvalidateResult();
                }
                catch (Exception ex) { ShowError(ex); }
                Repaint();
            });
        }

        EditorGUILayout.Space();
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Run test", GUILayout.Height(32))) RunTest();
        if (GUILayout.Button("Clear grid", GUILayout.Height(32))) ClearGrid();
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Test result", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(output.Split('\n')[0], resultType);
        EditorGUILayout.TextArea(output, GUILayout.MinHeight(180));
        if (GUILayout.Button("Copy result")) EditorGUIUtility.systemCopyBuffer = output;
        EditorGUILayout.EndScrollView();
    }

    private void RunTest()
    {
        // Stable order so noncommutative modifier effects are reproducible.
        var components = grid.OrderBy(p => p.Key.y).ThenBy(p => p.Key.x)
            .Select(p => p.Value).ToList();
        var beforeStats = new Dictionary<StatComponent, float>();
        var sourceStats = new Dictionary<StatComponent, Stat>();
        var testStats = new List<Stat>();
        Enchantment result = null;
        var report = new StringBuilder();
        try
        {
            // Keep the selected assets on the grid, but give the generator one
            // independent copy per component because it mutates input stats.
            foreach (var c in components.OfType<StatComponent>())
            {
                if (c.stat == null)
                    throw new InvalidOperationException($"Select a Stat from {StatsFolder} for the component at ({c.X}, {c.Y}).");
                var copy = Instantiate(c.stat);
                copy.hideFlags = HideFlags.HideAndDontSave;
                copy.name = c.stat.name;
                testStats.Add(copy);
                sourceStats.Add(c, c.stat);
                c.stat = copy;
            }

            // Simulate freshly placed components, not a previous test's graph.
            foreach (var component in components)
            {
                component.AdjacentComponents.Clear();
                if (component is StatComponent statComponent && !ReferenceEquals(statComponent.stat, null))
                    beforeStats[statComponent] = statComponent.stat.StatValue;
            }

            bool success = EnchantmentCreator.GenerateFromComponents(components, out result);
            report.AppendLine(success ? "TRUE — Enchantment generated" : "FALSE — Enchantment invalid");
            report.AppendLine($"Components: {components.Count}; total size: {components.Sum(c => (float)c.Size):0.###} / {EnchantmentCreator.DetermineMaxSize(components):0.###}");
            if (!success)
            {
                AppendDiagnostics(report, components);
                if (result != null) report.AppendLine("Unexpected: generator returned false with a non-null result.");
            }
            else
            {
                if (result == null)
                    report.AppendLine("ERROR: generator returned true with a null result.");
                else
                {
                    report.AppendLine("\nGenerated enchantment (actual fields):");
                    DumpObject(report, result, 0, new List<object>());
                }

                report.AppendLine("\nInput stat changes (not necessarily included in the result):");
                foreach (var component in components.OfType<StatComponent>())
                {
                    if (ReferenceEquals(component.stat, null))
                    {
                        report.AppendLine($"  ({component.X}, {component.Y}): null stat");
                        continue;
                    }
                    string before = beforeStats.TryGetValue(component, out float value) ? value.ToString("0.###") : "?";
                    report.AppendLine($"  ({component.X}, {component.Y}) {component.stat.GetType().Name}: {before} -> {component.stat.StatValue:0.###}");
                    report.Append("    Stat details: ");
                    DumpObject(report, component.stat, 2, new List<object>());
                }
                report.AppendLine("\nConnections calculated by generator:");
                foreach (var c in components)
                    report.AppendLine($"  ({c.X}, {c.Y}) {ShortName(c.GetType())}: " +
                        string.Join(", ", c.AdjacentComponents.Select(a => $"({a.X}, {a.Y})")));
            }
            output = report.ToString();
            resultType = success && result != null ? MessageType.Info : MessageType.Warning;
            Debug.Log(output);
        }
        catch (Exception ex)
        {
            output = "ERROR — Generator threw an exception\n" + report + "\n" + ex;
            resultType = MessageType.Error;
            Debug.LogError(output);
        }
        finally
        {
            // Restore the original asset references even if generation throws.
            foreach (var entry in sourceStats)
                entry.Key.stat = entry.Value;
            foreach (var component in components)
                component.AdjacentComponents?.Clear();

            if (result != null)
            {
                // The shown generator creates a fresh StatCollection.
                // Do not destroy project assets or objects owned by the tester.
                foreach (FieldInfo field in InstanceFields(result.GetType()))
                    if (field.GetValue(result) is StatCollection collection && collection != null &&
                        !EditorUtility.IsPersistent(collection) &&
                        !temporaryObjects.Contains(collection))
                        DestroyImmediate(collection);
                if (!EditorUtility.IsPersistent(result))
                    DestroyImmediate(result);
            }
            foreach (var stat in testStats)
                if (stat != null) DestroyImmediate(stat);
        }
    }

    private static void AppendDiagnostics(StringBuilder report, List<EnchantmentComponent> components)
    {
        report.AppendLine("\nLayout diagnostics (independent of generator):");
        int coreCount = components.Count(c => c is CoreComponent);
        report.AppendLine($"  Core count: {coreCount} (expected 1)");
        var elements = components.OfType<ElementComponent>().Select(c => c.Element).Distinct().ToArray();
        report.AppendLine("  Element types: " + (elements.Length == 0 ? "None" : string.Join(", ", elements)));
        foreach (var c in components)
        {
            int count = components.Count(a => !ReferenceEquals(a, c) &&
                Mathf.Abs(c.X - a.X) + Mathf.Abs(c.Y - a.Y) == 1);
            if (count == 0)
                report.AppendLine($"  Isolated component: {ShortName(c.GetType())} at ({c.X}, {c.Y})");
        }
        if (components.Count > 0)
            report.AppendLine("  Fresh inputs have empty adjacency lists. If your generator checks those lists for validity, it must build adjacency first.");
    }

    // Component creation and editing. Uses reflection because the concrete
    // component constructors and field definitions were not supplied.
    private object CreateTemporary(Type type)
    {
        object instance;
        if (typeof(ScriptableObject).IsAssignableFrom(type))
        {
            var so = CreateInstance(type);
            so.hideFlags = HideFlags.HideAndDontSave;
            temporaryObjects.Add(so);
            instance = so;
        }
        else
            instance = Activator.CreateInstance(type, true);
        return instance;
    }

    private static void ShowTypeMenu(Type baseType, Action<Type> onSelect)
    {
        var types = TypeCache.GetTypesDerivedFrom(baseType).Concat(new[] { baseType })
            .Where(t => !t.IsAbstract && !t.IsInterface && !t.ContainsGenericParameters &&
                !typeof(Component).IsAssignableFrom(t) &&
                (typeof(ScriptableObject).IsAssignableFrom(t) || t.IsValueType ||
                t.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                    null, Type.EmptyTypes, null) != null))
            .Distinct().OrderBy(t => t.Name).ToArray();
        var menu = new GenericMenu();
        if (types.Length == 0)
            menu.AddDisabledItem(new GUIContent("No supported concrete types (constructor required)"));
        foreach (var type in types)
        {
            Type captured = type;
            menu.AddItem(new GUIContent(type.FullName ?? type.Name), false, () => onSelect(captured));
        }
        menu.ShowAsContext();
    }

    private void DrawFields(object target, int depth)
    {
        if (target == null || depth > 3) return;
        foreach (var field in InstanceFields(target.GetType()))
        {
            string name = FriendlyName(field.Name);
            if (target is EnchantmentComponent &&
                (name.Equals("X", StringComparison.OrdinalIgnoreCase) ||
                 name.Equals("Y", StringComparison.OrdinalIgnoreCase) ||
                 name.Equals("AdjacentComponents", StringComparison.OrdinalIgnoreCase))) continue;
            if (field.IsInitOnly || field.IsLiteral) continue;

            if (target is StatComponent statComponent && field.Name == nameof(StatComponent.stat))
            {
                DrawStatSelector(statComponent);
                continue;
            }

            object current = field.GetValue(target);
            Type type = field.FieldType;
            object next = current;
            EditorGUI.BeginChangeCheck();
            if (type == typeof(int)) next = EditorGUILayout.IntField(name, (int)current);
            else if (type == typeof(float)) next = EditorGUILayout.FloatField(name, (float)current);
            else if (type == typeof(double)) next = EditorGUILayout.DoubleField(name, (double)current);
            else if (type == typeof(bool)) next = EditorGUILayout.Toggle(name, (bool)current);
            else if (type == typeof(string)) next = EditorGUILayout.TextField(name, (string)current ?? "");
            else if (type.IsEnum) next = EditorGUILayout.EnumPopup(name, (Enum)current);
            else if (type == typeof(Vector2)) next = EditorGUILayout.Vector2Field(name, (Vector2)current);
            else if (type == typeof(Vector2Int)) next = EditorGUILayout.Vector2IntField(name, (Vector2Int)current);
            else if (typeof(IList).IsAssignableFrom(type))
                EditorGUILayout.LabelField(name, "Collection (not edited here)");
            else if (type.IsClass && type != typeof(object) && depth < 3 &&
                (!typeof(Object).IsAssignableFrom(type) || typeof(ScriptableObject).IsAssignableFrom(type)))
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField(name + ": " + (current == null ? "null" : current.GetType().Name), EditorStyles.boldLabel);
                if (current == null)
                {
                    if (GUILayout.Button("Create " + name))
                    {
                        FieldInfo captured = field;
                        object owner = target;
                        ShowTypeMenu(type, chosen =>
                        {
                            try { captured.SetValue(owner, CreateTemporary(chosen)); InvalidateResult(); }
                            catch (Exception ex) { ShowError(ex); }
                            Repaint();
                        });
                    }
                }
                else if (current is Object asset && EditorUtility.IsPersistent(asset))
                    EditorGUILayout.HelpBox("Project asset; not editable by this temporary tester.", MessageType.Info);
                else if (!ReferenceEquals(current, target))
                    DrawFields(current, depth + 1);
                EditorGUILayout.EndVertical();
            }
            else EditorGUILayout.LabelField(name, current?.ToString() ?? "null");

            if (EditorGUI.EndChangeCheck() && !Equals(current, next))
            {
                try { field.SetValue(target, next); InvalidateResult(); }
                catch (Exception ex) { ShowError(ex); }
            }
        }
    }

    private void DrawStatSelector(StatComponent component)
    {
        int index = Array.IndexOf(availableStats, component.stat) + 1;
        EditorGUI.BeginChangeCheck();
        int nextIndex = EditorGUILayout.Popup("Stat", index, statOptions);
        if (EditorGUI.EndChangeCheck())
        {
            component.stat = nextIndex == 0 ? null : availableStats[nextIndex - 1];
            InvalidateResult();
        }

        if (availableStats.Length == 0)
            EditorGUILayout.HelpBox($"No Stat assets found in {StatsFolder}. Create one there using Create > Stats > Stat.", MessageType.Warning);
        else if (component.stat == null)
            EditorGUILayout.HelpBox("Select a stat asset before running the test.", MessageType.Info);

        if (component.stat != null)
        {
            EditorGUILayout.LabelField("Stat name", component.stat.StatName);
            EditorGUILayout.LabelField("Base value", component.stat.StatValue.ToString("0.###"));
            EditorGUILayout.LabelField("Asset", AssetDatabase.GetAssetPath(component.stat), EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.HelpBox("Tests use a temporary copy of this stat. The source asset stays unchanged.", MessageType.Info);
        }
    }

    private static IEnumerable<FieldInfo> InstanceFields(Type type)
    {
        for (Type t = type; t != null && t != typeof(object) && t != typeof(ScriptableObject)
            && t != typeof(Object); t = t.BaseType)
            foreach (var field in t.GetFields(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                if (!field.IsStatic && !typeof(Delegate).IsAssignableFrom(field.FieldType))
                    yield return field;
    }

    private static string FriendlyName(string name)
    {
        if (name.StartsWith("<") && name.Contains(">"))
            name = name.Substring(1, name.IndexOf('>') - 1);
        return name.TrimStart('_');
    }

    private static string ShortName(Type type)
    {
        string name = type.Name.Replace("Component", "");
        return name.Length > 9 ? name.Substring(0, 8) + "…" : name;
    }

    private static void SetCoordinate(EnchantmentComponent target, string name, int value)
    {
        SetCoordinateOrField(target, name, value);
        if ((name == "X" && target.X != value) || (name == "Y" && target.Y != value))
            throw new InvalidOperationException("Could not assign coordinate " + name);
    }

    private static void SetCoordinateOrField(object target, string name, object value)
    {
        for (Type t = target.GetType(); t != null; t = t.BaseType)
        {
            var property = t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (property != null && property.GetSetMethod(true) != null)
            {
                property.SetValue(target, ConvertIfNeeded(value, property.PropertyType));
                return;
            }
        }
        foreach (var field in InstanceFields(target.GetType()))
            if (FriendlyName(field.Name).Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                field.SetValue(target, ConvertIfNeeded(value, field.FieldType));
                return;
            }
        throw new InvalidOperationException("No writable member found for " + name +
            ". Adapt SetCoordinateOrField to your component API.");
    }

    private static object ConvertIfNeeded(object value, Type type)
    {
        return type.IsInstanceOfType(value) ? value : Convert.ChangeType(value, type);
    }

    private static void DumpObject(StringBuilder report, object value, int depth, List<object> ancestors)
    {
        if (value == null) { report.AppendLine("null"); return; }
        Type type = value.GetType();
        if (type.IsPrimitive || type.IsEnum || value is string || value is decimal)
        { report.AppendLine(value.ToString()); return; }
        if (depth >= 5 || ancestors.Any(a => ReferenceEquals(a, value)))
        { report.AppendLine(type.Name + " (reference)"); return; }
        report.AppendLine(type.Name);
        ancestors.Add(value);
        string indent = new string(' ', (depth + 1) * 2);
        if (value is IList list)
        {
            report.AppendLine(indent + "Count: " + list.Count);
            for (int i = 0; i < Math.Min(list.Count, 50); i++)
            {
                report.Append(indent).Append('[').Append(i).Append("]: ");
                DumpObject(report, list[i], depth + 1, ancestors);
            }
        }
        else
        {
            foreach (var field in InstanceFields(type))
            {
                report.Append(indent).Append(FriendlyName(field.Name)).Append(": ");
                DumpObject(report, field.GetValue(value), depth + 1, ancestors);
            }
        }
        ancestors.RemoveAt(ancestors.Count - 1);
    }

    private void InvalidateResult()
    {
        output = "Layout changed. Run a new test.";
        resultType = MessageType.Info;
    }

    private void ShowError(Exception ex)
    {
        output = "ERROR — " + ex.GetBaseException().Message;
        resultType = MessageType.Error;
        Debug.LogException(ex);
    }

    private void ClearGrid()
    {
        grid.Clear();
        foreach (var obj in temporaryObjects)
            if (obj != null && !EditorUtility.IsPersistent(obj)) DestroyImmediate(obj);
        temporaryObjects.Clear();
        InvalidateResult();
    }

    private void OnDisable()
    {
        EditorApplication.projectChanged -= RefreshStatAssets;
        ClearGrid();
    }
}
#endif
