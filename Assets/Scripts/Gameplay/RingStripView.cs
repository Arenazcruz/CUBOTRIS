using UnityEngine;
using UnityEngine.UI;

namespace Cubotris.Gameplay
{
    /// <summary>
    /// Cinta del anillo: las 4 caras desenrolladas como perfil de alturas, con el mejor tramo en blanco
    /// y las columnas que faltan en rojo. Una sola malla de UI, como MiniBoardView.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RingStripView : MaskableGraphic
    {
        public GameController game;
        public Text progressText;
        public CanvasGroup group;
        [SerializeField] private Color profileColor = new Color(.42f, .55f, .65f, 1);
        [SerializeField] private Color activeFaceColor = new Color(.47f, .9f, .75f, .22f);
        [SerializeField] private Color runColor = Color.white;
        [SerializeField] private Color missingColor = new Color(1f, .33f, .38f, 1);
        [SerializeField] private Color separatorColor = new Color(.65f, .75f, .82f, .8f);

        [SerializeField] private Color highlightColor = new Color(1f, 1f, .6f, 1);
        private readonly System.Collections.Generic.List<int[]> highlighted = new System.Collections.Generic.List<int[]>();
        private float highlightLeft;
        public bool IsHighlighting => highlighted.Count > 0;

        /// <summary>Ilumina las vueltas recién borradas durante unos segundos (solo vista).</summary>
        public void Highlight(System.Collections.Generic.IReadOnlyList<int[]> loops, float seconds)
        {
            highlighted.Clear();
            highlighted.AddRange(loops);
            highlightLeft = seconds;
            SetVerticesDirty();
        }

        private CubotrisSession session;
        private int versionSum = int.MinValue, activeFace = -1;
        private RingRun run;
        public RingRun Run => run;

        private void LateUpdate()
        {
            var current = game != null ? game.Session : null;
            if (current == null) return;
            // Solo tiene sentido en Modo Vuelta: en Clásico cada cara se borra por separado.
            bool visible = current.LineRule == LineRuleKind.Vuelta;
            // Se oculta con alfa (no desactivando) para que esta vista siga escuchando a la sesión.
            if (group != null) group.alpha = visible ? 1 : 0;
            if (highlighted.Count > 0 && (highlightLeft -= Time.deltaTime) <= 0) { highlighted.Clear(); SetVerticesDirty(); }
            if (!visible) return;
            Display(current, current.ActiveFace);
        }

        public void Display(CubotrisSession value, int face)
        {
            int sum = 0;
            foreach (var board in value.Faces) sum = unchecked(sum * 31 + board.Version);
            if (value == session && sum == versionSum && face == activeFace) return;
            session = value; versionSum = sum; activeFace = face;
            int width = CubotrisSession.FaceCount * CubotrisSession.FaceWidth;
            run = RingProgress.Best(Filled, width, value.Faces[0].Height, RingLineRule.EscalonMaximo);
            if (progressText != null) progressText.text = run.Length + "/" + width;
            SetVerticesDirty();
        }

        private bool Filled(int x, int y) => session.Faces[x / CubotrisSession.FaceWidth][x % CubotrisSession.FaceWidth, y].HasValue;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (session == null) return;
            Rect rect = rectTransform.rect;
            int width = CubotrisSession.FaceCount * CubotrisSession.FaceWidth, height = session.Faces[0].Height;
            float column = rect.width / width, row = rect.height / height;

            Quad(mesh, rect.xMin + activeFace * CubotrisSession.FaceWidth * column, rect.yMin, CubotrisSession.FaceWidth * column, rect.height, activeFaceColor);
            for (int x = 0; x < width; x++)
            {
                int top = 0;
                for (int y = height - 1; y >= 0; y--) if (Filled(x, y)) { top = y + 1; break; }
                float left = rect.xMin + x * column + column * .1f, barWidth = column * .8f;
                if (top > 0) Quad(mesh, left, rect.yMin, barWidth, top * row, profileColor);
                if (run.Contains(x, width))
                {
                    int h = run.Heights[((x - run.Start) % width + width) % width];
                    Quad(mesh, left, rect.yMin + h * row, barWidth, Mathf.Max(row, 4), runColor);
                }
                else
                {
                    // Columna que falta: franja roja translúcida para que se vea aunque esté vacía.
                    Quad(mesh, left, rect.yMin, barWidth, rect.height, new Color(missingColor.r, missingColor.g, missingColor.b, .3f));
                    Quad(mesh, left, rect.yMin, barWidth, Mathf.Max(row, 4), missingColor);
                }
            }
            // Vueltas recién cerradas: sus alturas (antes del borrado) brillan sobre el perfil.
            for (int l = 0; l < highlighted.Count; l++)
                for (int x = 0; x < width && x < highlighted[l].Length; x++)
                {
                    int h = highlighted[l][x];
                    for (int j = l - 1; j >= 0; j--) if (h >= highlighted[j][x]) h++;
                    Quad(mesh, rect.xMin + x * column, rect.yMin + h * row, column, Mathf.Max(row, 4), highlightColor);
                }
            for (int face = 1; face < CubotrisSession.FaceCount; face++)
                Quad(mesh, rect.xMin + face * CubotrisSession.FaceWidth * column - 1, rect.yMin, 2, rect.height, separatorColor);
        }

        private void Quad(VertexHelper mesh, float left, float bottom, float w, float h, Color tint)
        {
            Color c = color * tint;
            int start = mesh.currentVertCount;
            mesh.AddVert(new Vector3(left, bottom), c, Vector2.zero);
            mesh.AddVert(new Vector3(left, bottom + h), c, Vector2.zero);
            mesh.AddVert(new Vector3(left + w, bottom + h), c, Vector2.zero);
            mesh.AddVert(new Vector3(left + w, bottom), c, Vector2.zero);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start + 2, start + 3, start);
        }
    }
}
