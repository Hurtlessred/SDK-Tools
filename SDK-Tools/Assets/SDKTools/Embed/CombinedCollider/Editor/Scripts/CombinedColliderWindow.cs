using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace SDKTools.CombinedCollider.Editor
{
    public class RigidbodyTarget
    {
        public class ColliderTarget
        {
            private GameObject m_GameObject;
            public GameObject GameObject => m_GameObject;

            private Collider[] m_Colliders;
            public Collider[] Colliders => m_Colliders;

            public Collider Collider => m_Colliders[0];

            public bool IsValid => m_Colliders.Length == 1;

            public bool HasNoCollider => m_Colliders.Length == 0;
            public bool HasMultipleColliders => m_Colliders.Length > 1;

            public ColliderTarget(GameObject go)
            {
                m_GameObject = go;
                m_Colliders = go.GetComponents<Collider>();
            }
        }

        private GameObject m_GameObject;
        public GameObject GameObject => m_GameObject;

        private Rigidbody m_Rigidbody;
        public Rigidbody Rigidbody => m_Rigidbody;

        private List<ColliderTarget> m_ColliderTargets = new List<ColliderTarget>();
        public IReadOnlyList<ColliderTarget> ColliderTargets => m_ColliderTargets;

        public RigidbodyTarget(Rigidbody rigidbody)
        {
            m_GameObject = rigidbody.gameObject;
            m_Rigidbody = rigidbody;
            var transforms = m_GameObject.GetComponentsInChildren<Transform>();

            foreach (var transform in transforms)
            {
                if (transform == m_GameObject.transform) { continue; }

                m_ColliderTargets.Add(new ColliderTarget(transform.gameObject));
            }
        }
    }

    public class CombinedColliderWindow : EditorWindow
    {
        private const int RowHeight = 20;
        private const int Indent = 15;

        private List<CombinedColliderManager> m_Managers = new List<CombinedColliderManager>();
        private List<RigidbodyTarget> m_RigidbodyTargets = new List<RigidbodyTarget>();
        private Vector2 m_ScrollPos;

        [MenuItem("Window/Combined Collider")]
        private static void Open()
        {
            GetWindow<CombinedColliderWindow>("Combined Collider");
        }

        private void OnEnable()
        {
            EditorSceneManager.activeSceneChangedInEditMode += ChangedActiveScene;
            Undo.undoRedoPerformed += Repaint;

            RefreshTargets();
        }

        private void OnDisable()
        {
            EditorSceneManager.activeSceneChangedInEditMode -= ChangedActiveScene;
            Undo.undoRedoPerformed -= Repaint;
        }

        private void ChangedActiveScene(Scene current, Scene next)
        {
            RefreshTargets();
        }

        private void AttachScripts()
        {
            Undo.SetCurrentGroupName("Attach CombinedCollider scripts to listed objects");
            int group = Undo.GetCurrentGroup();

            foreach (var targetR in m_RigidbodyTargets)
            {
                foreach (var targetC in targetR.ColliderTargets)
                {
                    if (targetC.IsValid && targetC.GameObject.GetComponent<ColliderStatus>() == null)
                    {
                        Undo.AddComponent<ColliderStatus>(targetC.GameObject);
                    }
                }

                if (targetR.GameObject.GetComponent<CombinedCollider>() == null)
                {
                    Undo.AddComponent<CombinedCollider>(targetR.GameObject);
                }
            }

            Undo.CollapseUndoOperations(group);
        }

        private void RemoveScripts()
        {
            Undo.SetCurrentGroupName("Remove CombinedCollider scripts from listed objects");
            int group = Undo.GetCurrentGroup();

            foreach (var targetR in m_RigidbodyTargets)
            {
                foreach (var targetC in targetR.ColliderTargets)
                {
                    if (targetC.GameObject.TryGetComponent<ColliderStatus>(out var cs))
                    {
                        Undo.DestroyObjectImmediate(cs);
                    }
                }

                if (targetR.GameObject.TryGetComponent<CombinedCollider>(out var cc))
                {
                    Undo.DestroyObjectImmediate(cc);
                }
            }

            Undo.CollapseUndoOperations(group);
        }

        private void RefreshTargets()
        {
            m_Managers.Clear();
            m_Managers.AddRange(FindObjectsOfType<CombinedColliderManager>());

            m_RigidbodyTargets.Clear();

            var rigidbodys = FindObjectsOfType<Rigidbody>();

            foreach (var rigidbody in rigidbodys)
            {
                m_RigidbodyTargets.Add(new RigidbodyTarget(rigidbody));
            }
        }

        private void OnGUI()
        {
            using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
            {
                if (GUILayout.Button("Attach", GUILayout.ExpandWidth(true), GUILayout.Height(RowHeight)))
                {
                    AttachScripts();
                }

                if (GUILayout.Button("Remove", GUILayout.ExpandWidth(true), GUILayout.Height(RowHeight)))
                {
                    RemoveScripts();
                }
            }

            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));

            if (GUILayout.Button("Refresh List", GUILayout.ExpandWidth(true), GUILayout.Height(RowHeight)))
            {
                RefreshTargets();
            }

            using (new EditorGUI.DisabledScope(true))
            {
                if (m_Managers.Count == 1)
                {
                    EditorGUILayout.ObjectField("Manager", m_Managers[0], typeof(CombinedColliderManager), true);
                }
                else if (m_Managers.Count == 0)
                {
                    EditorGUILayout.ObjectField("Manager", null, typeof(CombinedColliderManager), true);

                    using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
                    {
                        GUILayout.Space(10);
                        GUILayout.Label("No manager detected!", new GUIStyle { normal = new GUIStyleState { textColor = Color.red } });
                    }
                }
                else if (m_Managers.Count > 1)
                {
                    foreach (var manager in m_Managers)
                    {
                        EditorGUILayout.ObjectField("Manager", manager, typeof(CombinedColliderManager), true);
                    }

                    using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
                    {
                        GUILayout.Space(10);
                        GUILayout.Label("Multiple managers detected!", new GUIStyle { normal = new GUIStyleState { textColor = Color.red } });
                    }
                }
            }

            using (var scope = new EditorGUILayout.ScrollViewScope(m_ScrollPos))
            {
                m_ScrollPos = scope.scrollPosition;

                using (new EditorGUI.DisabledScope(true))
                {
                    foreach (var targetR in m_RigidbodyTargets)
                    {
                        using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
                        {
                            EditorGUILayout.ObjectField("", targetR.GameObject, typeof(GameObject), true);
                            GUILayout.Space(10);
                            GUILayout.Toggle(targetR.GameObject.GetComponent<CombinedCollider>() != null, "Attached", GUILayout.Width(80));
                        }

                        using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
                        {
                            GUILayout.Space(Indent * 1);
                            EditorGUILayout.ObjectField($"{nameof(CombinedCollider)} >", targetR.Rigidbody, typeof(Rigidbody), true);
                        }

                        foreach (var targetC in targetR.ColliderTargets)
                        {
                            using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
                            {
                                GUILayout.Space(Indent * 2);
                                EditorGUILayout.ObjectField("", targetC.GameObject, typeof(GameObject), true);

                                if (targetC.IsValid)
                                {
                                    GUILayout.Space(10);
                                    GUILayout.Toggle(targetC.GameObject.GetComponent<ColliderStatus>() != null, "Attached", GUILayout.Width(80));
                                }
                            }

                            foreach (var collider in targetC.Colliders)
                            {
                                using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
                                {
                                    GUILayout.Space(Indent * 3);
                                    EditorGUILayout.ObjectField($"{nameof(ColliderStatus)} >", collider, typeof(Collider), true);
                                }
                            }

                            if (targetC.HasMultipleColliders)
                            {
                                using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
                                {
                                    GUILayout.Space(Indent * 3);
                                    GUILayout.Label("Multiple Colliders attached to a single GameObject are not supported!", new GUIStyle { normal = new GUIStyleState { textColor = Color.red } });
                                }
                            }
                        }

                        GUILayout.Space(10);
                    }
                }
            }
        }
    }
}
