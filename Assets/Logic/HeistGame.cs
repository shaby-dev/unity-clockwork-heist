using UnityEngine;
namespace ClockworkHeist
{
    public sealed class HeistGame : MonoBehaviour
    {
        private Heist model;
        private bool paused, saved;
        private GUIStyle label;
        private void Awake()
        {
            MobileSettings.Apply();
            var camera = gameObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.04f, .08f, .13f);
        }
        private void StartGame() { model = new Heist(); paused = false; saved = false; }
        private void OnApplicationFocus(bool focused)
        {
            if (!focused) OnApplicationPause(true);
        }

        private void OnApplicationPause(bool value) { if (value && model != null) paused = true; }
        private bool Button(float x, float y, string title) => GUI.Button(new Rect(x, y, 180, 65), title);
        private void OnGUI()
        {
            if (label == null) label = new GUIStyle(GUI.skin.label) { fontSize = 22, wordWrap = true };
            GUI.skin.button.fontSize = 20;
            GUI.skin.box.fontSize = 18;
            Rect safe = Screen.safeArea;
            float scale = Mathf.Min(safe.width / 1000f, safe.height / 600f);
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.center.x - 500 * scale, Screen.height - safe.center.y - 300 * scale, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            GUI.Label(new Rect(30, 20, 950, 60), "Clockwork Heist", label);
            if (MobileSettings.Draw()) return;
            if (model == null)
            {
                GUI.Label(new Rect(30, 120, 920, 200), "Collect K and reach E. The guard watches its column on rows 1 to 3. Every move or wait advances the patrol.", label);
                GUI.Label(new Rect(30, 340, 900, 60), "Best score " + PlayerPrefs.GetInt("ClockworkHeist.best"), label);
                if (Button(30, 430, "Play")) StartGame();
                return;
            }
            bool won = model.Escaped;
            bool lost = model.Detected;
            if (won || lost)
            {
                int score = won ? Mathf.Max(100, 2000 - model.Turns * 50) : 0;
                if (!saved) { PlayerPrefs.SetInt("ClockworkHeist.best", Mathf.Max(score, PlayerPrefs.GetInt("ClockworkHeist.best"))); PlayerPrefs.Save(); saved = true; }
                GUI.Label(new Rect(30, 150, 900, 80), won ? "Complete! Score " + score : "Try again", label);
                if (Button(30, 300, "Retry")) StartGame();
                if (Button(300, 300, "Main menu")) model = null;
                return;
            }
            if (paused)
            {
                if (Button(30, 200, "Resume")) paused = false;
                if (Button(300, 200, "Main menu")) model = null;
                return;
            }
            for (int y = 0; y < 6; y++) for (int x = 0; x < 7; x++)
            {
                string tile = model.Tile(x, y).ToString();
                if (x == model.GuardX && y == 2) tile = "Guard";
                if (x == model.X && y == model.Y) tile = "You";
                GUI.Box(new Rect(30 + x * 70, 150 + y * 48, 68, 46), tile);
            }
            if (Button(560, 160, "Up")) model.Move(0, -1);
            if (Button(560, 310, "Down")) model.Move(0, 1);
            if (Button(510, 235, "Left")) model.Move(-1, 0);
            if (Button(750, 235, "Right")) model.Move(1, 0);
            if (Button(560, 390, "Wait")) model.Move(0, 0);
            if (Button(750, 510, "Pause")) paused = true;
        }
    }
}
