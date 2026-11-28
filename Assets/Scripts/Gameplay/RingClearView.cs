using System.Collections.Generic;
using UnityEngine;
namespace Cubotris.Gameplay
{
    /// <summary>
    /// Animación al cerrar vueltas (solo vista; la lógica ya borró y bajó los bloques):
    /// 0.25 s con las celdas de la vuelta iluminadas y lo de encima todavía en su sitio,
    /// y luego 0.15 s de caída de 1 celda. Ocurre durante el giro de cara, así que no bloquea más el input.
    /// </summary>
    public sealed class RingClearView : MonoBehaviour
    {
        public const float FlashSeconds = .25f, DropSeconds = .15f;
        public GameController game;
        public FaceTransitionView transition;
        public Transform board;
        public RingStripView strip;
        [SerializeField] private Color flashColor = new Color(1f, 1f, .85f, 1f);

        private sealed class FaceAnimation
        {
            public int face;
            public Transform root;
            public readonly List<Transform> blocks = new List<Transform>();
            public readonly List<Vector3> basePositions = new List<Vector3>();
            public readonly List<float> offsets = new List<float>();
        }

        private readonly List<int[]> loops = new List<int[]>();
        private readonly List<FaceAnimation> faces = new List<FaceAnimation>();
        private readonly List<SpriteRenderer> flashes = new List<SpriteRenderer>();
        private Transform flashRoot;
        private Sprite square;
        private int lockedFace, piecesLocked;
        private bool pending;
        private float elapsed = -1;
        public bool IsPlaying => elapsed >= 0;

        private void OnEnable() { if (game != null) game.PiecePlaced += OnPiecePlaced; }
        private void OnDisable() { if (game != null) game.PiecePlaced -= OnPiecePlaced; Finish(); }

        private void OnPiecePlaced(int cleared)
        {
            var session = game.Session;
            if (cleared <= 0 || session.LastLoops.Count == 0) return;
            Finish();
            loops.Clear(); loops.AddRange(session.LastLoops);
            // Se llama antes de que empiece el giro: la cara mostrada todavía es la que recibió la pieza.
            lockedFace = transition.DisplayedFace;
            piecesLocked = game.Model.PiecesLocked;
            // Los destellos son hijos del tablero: el giro copia el tablero saliente con ellos dentro.
            BuildFlashes(lockedFace);
            pending = true;
            elapsed = 0;
            if (strip != null) strip.Highlight(loops, FlashSeconds);
        }

        private void LateUpdate()
        {
            if (!IsPlaying) return;
            // Otra pieza fijada re-dibuja el tablero: se abandona la animación sin tocar posiciones.
            if (game.Session == null || game.Model.PiecesLocked != piecesLocked) { Abort(); return; }
            if (pending)
            {
                pending = false;
                // La copia saliente se crea junto al tablero (en la raíz si el tablero no tiene padre).
                var outgoing = !transition.IsPlaying ? null : board.parent != null ? board.parent.Find("OutgoingFace") : GameObject.Find("OutgoingFace")?.transform;
                if (outgoing != null) Track(outgoing, lockedFace);
                Track(board, game.Session.ActiveFace);
                PlaceFlashes(game.Session.ActiveFace);
            }
            elapsed += Time.deltaTime;
            bool flashing = elapsed < FlashSeconds;
            float drop = flashing ? 1 : 1 - Mathf.Clamp01((elapsed - FlashSeconds) / DropSeconds);
            foreach (var face in faces)
                for (int i = 0; i < face.blocks.Count; i++)
                    if (face.blocks[i] != null) face.blocks[i].localPosition = face.basePositions[i] + Vector3.up * face.offsets[i] * drop;
            SetFlashes(flashing, outgoingToo: true);
            if (elapsed >= FlashSeconds + DropSeconds) Finish();
        }

        // Posición antes del borrado de una celda que ahora está en (x, y): se deshacen las vueltas en orden inverso.
        private float OffsetBeforeClear(int column, int y)
        {
            int original = y;
            for (int i = loops.Count - 1; i >= 0; i--) if (original >= loops[i][column]) original++;
            return original - y;
        }

        private int HeightBeforeClear(int loop, int column)
        {
            int h = loops[loop][column];
            for (int j = loop - 1; j >= 0; j--) if (h >= loops[j][column]) h++;
            return h;
        }

        private void Track(Transform faceRoot, int face)
        {
            var placed = FindChild(faceRoot, "PlacedBlocksRoot");
            if (placed == null) return;
            var animation = new FaceAnimation { face = face, root = faceRoot };
            foreach (Transform block in placed)
            {
                var p = block.localPosition;
                int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y);
                if (x < 0 || x >= CubotrisSession.FaceWidth) continue;
                animation.blocks.Add(block); animation.basePositions.Add(p);
                animation.offsets.Add(OffsetBeforeClear(face * CubotrisSession.FaceWidth + x, y));
            }
            faces.Add(animation);
        }

        private void BuildFlashes(int face)
        {
            if (flashRoot == null)
            {
                flashRoot = new GameObject("RingFlash").transform;
                flashRoot.SetParent(board, false);
                var texture = Texture2D.whiteTexture;
                square = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), texture.width);
            }
            flashRoot.gameObject.SetActive(true);
            PlaceFlashes(face);
        }

        private void PlaceFlashes(int face)
        {
            int needed = loops.Count * CubotrisSession.FaceWidth;
            while (flashes.Count < needed)
            {
                var flash = new GameObject("Flash").AddComponent<SpriteRenderer>();
                flash.transform.SetParent(flashRoot, false);
                flash.sprite = square; flash.sortingOrder = 10;
                flash.transform.localScale = new Vector3(.96f, .96f, 1);
                flashes.Add(flash);
            }
            int n = 0;
            for (int l = 0; l < loops.Count; l++)
                for (int x = 0; x < CubotrisSession.FaceWidth; x++)
                    flashes[n++].transform.localPosition = new Vector3(x + .5f, HeightBeforeClear(l, face * CubotrisSession.FaceWidth + x) + .5f, 0);
            for (int i = 0; i < flashes.Count; i++) flashes[i].enabled = i < needed;
        }

        private void SetFlashes(bool visible, bool outgoingToo)
        {
            float pulse = .55f + .45f * Mathf.Sin(elapsed / FlashSeconds * Mathf.PI);
            var color = new Color(flashColor.r, flashColor.g, flashColor.b, flashColor.a * pulse);
            int needed = loops.Count * CubotrisSession.FaceWidth;
            for (int i = 0; i < needed && i < flashes.Count; i++) { flashes[i].enabled = visible; flashes[i].color = color; }
            if (!outgoingToo) return;
            foreach (var face in faces)
            {
                if (face.root == board) continue;
                var copy = face.root.Find("RingFlash");
                if (copy != null) foreach (var r in copy.GetComponentsInChildren<SpriteRenderer>()) { r.enabled = visible; r.color = color; }
            }
        }

        private void Finish()
        {
            foreach (var face in faces)
                for (int i = 0; i < face.blocks.Count; i++)
                    if (face.blocks[i] != null) face.blocks[i].localPosition = face.basePositions[i];
            Abort();
        }

        private void Abort()
        {
            faces.Clear();
            if (flashRoot != null) flashRoot.gameObject.SetActive(false);
            pending = false;
            elapsed = -1;
        }

        private static Transform FindChild(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            return null;
        }
    }
}
