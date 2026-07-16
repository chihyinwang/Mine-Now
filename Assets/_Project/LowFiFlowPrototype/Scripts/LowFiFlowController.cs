using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.LowFiFlowPrototype
{
    // THROWAWAY PROTOTYPE: flow and teaching sequence only. Do not productionise this class.
    internal sealed class LowFiFlowController : MonoBehaviour
    {
        private enum PrototypeScene
        {
            Tutorial,
            Stationary,
            Moving,
            Advanced
        }

        private static readonly string[] SceneNames =
        {
            "LowFiFlow_Tutorial",
            "LowFiFlow_01_Stationary",
            "LowFiFlow_02_Moving",
            "LowFiFlow_03_Advanced"
        };

        private static readonly Color Background = new Color(0.035f, 0.052f, 0.067f, 1f);
        private static readonly Color TargetColor = new Color(0.18f, 0.7f, 0.92f, 1f);
        private static readonly Color ThiefColor = new Color(0.95f, 0.28f, 0.3f, 1f);
        private static readonly Color DistractorColor = new Color(0.72f, 0.42f, 0.96f, 1f);
        private static readonly Color Outline = new Color(0.42f, 0.53f, 0.59f, 0.88f);
        private static readonly Color CueGood = new Color(0.38f, 0.94f, 0.6f, 1f);
        private static readonly Color CueBad = new Color(1f, 0.48f, 0.36f, 1f);

        private PrototypeScene _scene;
        private Transform _world;
        private LowFiPerson _target;
        private LowFiPerson _thief;
        private LowFiPerson _distractor;
        private readonly List<LowFiPerson> _targets = new List<LowFiPerson>();
        private int _phase;
        private int _selected = -1;
        private int _advancedEncounter;
        private float _phaseTime;
        private Vector3 _thiefStart;
        private string _title;
        private string _objective;
        private string _message;
        private string _eventLabel = "";
        private TextMesh _worldEvent;

        private GUIStyle _panelStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _smallStyle;
        private GUIStyle _buttonStyle;
        private GUIStyle _cueStyle;
        private Font _uiFont;
        private Texture2D _panelTexture;

        private void Awake()
        {
            var sceneName = SceneManager.GetActiveScene().name;
            _scene = sceneName == SceneNames[1]
                ? PrototypeScene.Stationary
                : sceneName == SceneNames[2]
                    ? PrototypeScene.Moving
                    : sceneName == SceneNames[3]
                        ? PrototypeScene.Advanced
                        : PrototypeScene.Tutorial;

            ConfigureCamera();
            BuildCurrentScene();
        }

        private void Update()
        {
            _phaseTime += Time.deltaTime;
            switch (_scene)
            {
                case PrototypeScene.Tutorial:
                    UpdateTutorial();
                    break;
                case PrototypeScene.Stationary:
                    UpdateStationary();
                    break;
                case PrototypeScene.Moving:
                    UpdateMoving();
                    break;
                case PrototypeScene.Advanced:
                    UpdateAdvanced();
                    break;
            }
        }

        private void ConfigureCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var cameraObject = new GameObject("Prototype Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }

            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.transform.rotation = Quaternion.identity;
            camera.orthographic = true;
            camera.orthographicSize = 5.15f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Background;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 50f;
        }

        private void BuildCurrentScene()
        {
            _world = new GameObject("Labelled Placeholder World").transform;
            _world.position = new Vector3(0f, -0.35f, 0f);

            switch (_scene)
            {
                case PrototypeScene.Tutorial:
                    BuildTutorial();
                    break;
                case PrototypeScene.Stationary:
                    BuildStationary();
                    break;
                case PrototypeScene.Moving:
                    BuildMoving();
                    break;
                case PrototypeScene.Advanced:
                    BuildAdvancedBrush();
                    break;
            }
        }

        private LowFiPerson Person(
            string name,
            string label,
            Vector3 position,
            Color color,
            bool showAttention = true)
        {
            var personObject = new GameObject(name);
            personObject.transform.SetParent(_world, false);
            personObject.transform.localPosition = position;
            var person = personObject.AddComponent<LowFiPerson>();
            person.Initialize(label, color, showAttention);
            return person;
        }

        private void BuildTutorial()
        {
            _title = "TUTORIAL — COMPLETE STEAL + ABORT";
            _objective = "Learn one decision: act only while PHONE ACCESSIBLE + MONITORING REDUCED are both true.";
            _message = "Attempt 1/2: select the stationary target. The pink phone is protruding from an open tote — it is not held.";
            _phase = 0;
            _selected = -1;
            _phaseTime = 0f;

            LowFiVisuals.Area("Bus Stop", _world, new Rect(-3.1f, -2.05f, 6.9f, 4.15f), "BUS STOP / WAITING AREA", Outline);
            LowFiVisuals.Area("Timetable", _world, new Rect(2.3f, 0.25f, 1.15f, 1.45f), "TIMETABLE\nDISTRACTION", new Color(0.95f, 0.72f, 0.2f, 0.9f));
            LowFiVisuals.Area("Bag", _world, new Rect(0.22f, -0.72f, 1.35f, 0.62f), "OPEN TOTE / PHONE PROTRUDES", new Color(1f, 0.3f, 0.7f, 0.9f));
            LowFiVisuals.Route("Approach Route", _world, new Vector3(-6f, -1.2f), new Vector3(0.05f, -0.4f), "APPROACH → REACH → LEAVE");

            _target = Person("Tutorial Target", "TARGET", new Vector3(0.6f, -0.15f), TargetColor);
            _target.SetRiskState(true, true, Vector2.right);
            _target.SetStateLabelVisible(true);

            _thiefStart = new Vector3(-6f, -1.2f, 0f);
            _thief = Person("Player Thief", "PLAYER", _thiefStart, ThiefColor, false);
            _thief.SetRiskState(false, false, Vector2.right);
            _thief.SetStateLabelVisible(false);
        }

        private void UpdateTutorial()
        {
            if (_phase == 2)
            {
                FaceMovement(_thief, Vector2.right);
                Move(_thief, _target.transform.localPosition + Vector3.left * 0.55f, 2.25f);
                if (Distance(_thief, _target) < 0.72f)
                {
                    SetPhase(3, "In reachable distance. The steal completes because both taught conditions stayed true.");
                }
            }
            else if (_phase == 3 && _phaseTime > 0.75f)
            {
                _target.SetPhoneStolen(true);
                _thief.SetCarryingPhone(true);
                SetPhase(4, "SUCCESS. Proximity was shown by the approach; it was not a separate quiz or rule.");
            }
            else if (_phase == 6)
            {
                FaceMovement(_thief, Vector2.right);
                Move(_thief, _target.transform.localPosition + Vector3.left * 0.55f, 1.85f);
                if (Distance(_thief, _target) < 2.05f)
                {
                    var lookAtThief = (_thief.transform.localPosition - _target.transform.localPosition).normalized;
                    _target.SetRiskState(true, false, lookAtThief);
                    SetPhase(7, "CONDITION CHANGED: the target turns back and monitoring is restored. Abort now.");
                }
            }
            else if (_phase == 8)
            {
                FaceMovement(_thief, Vector2.left);
                Move(_thief, _thiefStart, 2.5f);
                if (Vector3.Distance(_thief.transform.localPosition, _thiefStart) < 0.06f)
                {
                    SetPhase(9, "TUTORIAL COMPLETE. You practised the whole steal once, then aborted when one condition changed.");
                }
            }
        }

        private void BeginTutorialSecondAttempt()
        {
            _target.SetPhoneStolen(false);
            _target.SetRiskState(true, true, Vector2.right);
            _thief.SetCarryingPhone(false);
            _thief.transform.localPosition = _thiefStart;
            _thief.SetSelected(false);
            _target.SetSelected(true);
            _selected = 0;
            SetPhase(5, "Attempt 2/2: both conditions begin true, but watch for a change while approaching.");
        }

        private void BuildStationary()
        {
            _title = "SCENE 1 — STATIONARY TARGETS";
            _objective = "Apply the same two-condition check independently; no new mechanic is introduced.";
            _message = "Three people are stationary in a bus queue. Inspect their phone and attention cues, then select one.";
            _phase = 0;
            _selected = -1;
            _phaseTime = 0f;

            LowFiVisuals.Area("Queue", _world, new Rect(-1.9f, -2.3f, 8.2f, 4.6f), "BUS QUEUE / PEOPLE WAITING", Outline);
            LowFiVisuals.Area("Bus Door", _world, new Rect(5.2f, -0.9f, 1.1f, 1.8f), "BUS DOOR", new Color(0.48f, 0.8f, 0.9f, 0.9f));
            LowFiVisuals.Area("Queue Task", _world, new Rect(2.15f, 0.45f, 1.2f, 1.2f), "FARE / QUEUE\nDISTRACTION", new Color(0.95f, 0.72f, 0.2f, 0.9f));
            LowFiVisuals.Route("Player Route", _world, new Vector3(-6.4f, -1.45f), new Vector3(1.2f, -0.4f), "CHOOSE, THEN APPROACH");

            var targetA = Person("Target A", "A", new Vector3(0.15f, 1.05f), TargetColor);
            targetA.SetRiskState(false, true, Vector2.right);
            var targetB = Person("Target B", "B", new Vector3(2.15f, -1.05f), TargetColor);
            targetB.SetRiskState(true, false, Vector2.left);
            var targetC = Person("Target C", "C", new Vector3(4.1f, 1.05f), TargetColor);
            targetC.SetRiskState(true, true, Vector2.right);
            _targets.Add(targetA);
            _targets.Add(targetB);
            _targets.Add(targetC);

            _thiefStart = new Vector3(-6.4f, -1.45f, 0f);
            _thief = Person("Player Thief", "PLAYER", _thiefStart, ThiefColor, false);
            _thief.SetRiskState(false, false, Vector2.right);
            _thief.SetStateLabelVisible(false);
        }

        private void UpdateStationary()
        {
            if (_phase != 2 || _selected < 0)
            {
                return;
            }

            _target = _targets[_selected];
            var direction = (_target.transform.localPosition - _thief.transform.localPosition).normalized;
            FaceMovement(_thief, direction);
            Move(_thief, _target.transform.localPosition - direction * 0.58f, 2.25f);
            if (Distance(_thief, _target) >= 0.74f)
            {
                return;
            }

            if (_selected == 0)
            {
                SetPhase(3, "NO ACCESS: attention was reduced, but the phone was secured. Both conditions are required.");
            }
            else if (_selected == 1)
            {
                SetPhase(3, "NOTICED: the phone was accessible, but monitoring was active. Both conditions are required.");
            }
            else
            {
                _target.SetPhoneStolen(true);
                _thief.SetCarryingPhone(true);
                SetPhase(3, "SUCCESS: phone accessible + monitoring reduced. This is the same rule from the tutorial.");
            }
        }

        private void ResetStationary()
        {
            foreach (var person in _targets)
            {
                person.SetSelected(false);
                person.SetPhoneStolen(false);
            }
            _thief.transform.localPosition = _thiefStart;
            _thief.SetCarryingPhone(false);
            _selected = -1;
            SetPhase(0, "Try another stationary target. The context changes; the two-condition check does not.");
        }

        private void BuildMoving()
        {
            _title = "SCENE 2 — MOVING TARGET";
            _objective = "Use the same two cues while the risk window changes over time; approach from behind and abort if attention returns.";
            _message = "Select the walker, then send only while the walker is distracted by the shop display.";
            _phase = 0;
            _selected = -1;
            _phaseTime = 0f;

            LowFiVisuals.Area("Walking Lane", _world, new Rect(-6.8f, -1.5f, 13.6f, 3f), "PEDESTRIAN ROUTE / MOVING TARGET", Outline);
            LowFiVisuals.Area("Shop Window", _world, new Rect(-1.2f, 1.05f, 3.9f, 1.05f), "SHOP DISPLAY / WAYFINDING\nMONITORING REDUCED HERE", new Color(0.95f, 0.72f, 0.2f, 0.9f));
            LowFiVisuals.Route("Walking Route", _world, new Vector3(-4f, 0f), new Vector3(6.2f, 0f), "TARGET KEEPS WALKING →");

            _target = Person("Moving Target", "WALKER", new Vector3(-4f, 0f), TargetColor);
            _target.SetRiskState(true, false, Vector2.right);
            _target.SetStateLabelVisible(true);

            _thiefStart = new Vector3(-5.4f, -1.65f, 0f);
            _thief = Person("Player Thief", "PLAYER", _thiefStart, ThiefColor, false);
            _thief.SetRiskState(false, false, Vector2.right);
            _thief.SetStateLabelVisible(false);
        }

        private void UpdateMoving()
        {
            if (_phase <= 3)
            {
                _target.transform.localPosition += Vector3.right * (0.68f * Time.deltaTime);
                if (_phase <= 1 && _target.transform.localPosition.x > 6.1f)
                {
                    _target.transform.localPosition = new Vector3(-4f, 0f, 0f);
                    _thief.transform.localPosition = _thiefStart;
                }

                var distracted = _target.transform.localPosition.x >= -1.15f && _target.transform.localPosition.x <= 2.75f;
                var facing = distracted ? new Vector2(0.35f, 1f) : Vector2.right;
                _target.SetRiskState(true, distracted, facing);
            }

            if (_phase == 2)
            {
                var approachPoint = _target.transform.localPosition + Vector3.left * 0.55f;
                FaceMovement(_thief, Vector2.right);
                Move(_thief, approachPoint, 2.55f);

                if (!_target.MonitoringReduced)
                {
                    SetPhase(3, "RISK WINDOW CLOSED: the walker looks forward again. Abort rather than force the attempt.");
                }
                else if (Distance(_thief, _target) < 0.72f)
                {
                    _target.SetPhoneStolen(true);
                    _thief.SetCarryingPhone(true);
                    SetPhase(4, "SUCCESS: you reached the moving target before monitoring returned.");
                }
            }
            else if (_phase == 5)
            {
                FaceMovement(_thief, Vector2.left);
                Move(_thief, _thiefStart, 2.7f);
                if (Vector3.Distance(_thief.transform.localPosition, _thiefStart) < 0.06f)
                {
                    _target.SetSelected(false);
                    _selected = -1;
                    SetPhase(0, "Attempt safely ended. Watch the attention direction and try the changing risk window again.");
                }
            }
        }

        private void ResetMoving()
        {
            _target.transform.localPosition = new Vector3(-4f, 0f, 0f);
            _target.SetRiskState(true, false, Vector2.right);
            _target.SetPhoneStolen(false);
            _target.SetSelected(false);
            _thief.transform.localPosition = _thiefStart;
            _thief.SetCarryingPhone(false);
            _selected = -1;
            SetPhase(0, "Watch the walker enter the marked distraction zone, then choose when to begin.");
        }

        private void BuildAdvancedBrush()
        {
            _advancedEncounter = 0;
            _title = "SCENE 3A — SCRIPTED BRUSH-PAST";
            _objective = "Recognise light contact as encounter context; the core decision still uses only the same two risk cues.";
            _message = "Select the target. The brush-past happens automatically when the paths cross — it is not a new player control.";
            _phase = 0;
            _selected = -1;
            _phaseTime = 0f;

            LowFiVisuals.Area("Narrow Passage", _world, new Rect(-5.6f, -1.5f, 11.2f, 3f), "NARROW PASSAGE / LIGHT CROWD CONTEXT", Outline);
            LowFiVisuals.Route("Target Route", _world, new Vector3(-3.8f, 0.25f), new Vector3(3.8f, 0.25f), "TARGET →");
            LowFiVisuals.Route("Thief Route", _world, new Vector3(3.8f, -0.25f), new Vector3(-3.8f, -0.25f), "← PLAYER");

            _target = Person("Brush Target", "TARGET", new Vector3(-3.8f, 0.25f), TargetColor);
            _target.SetRiskState(true, true, new Vector2(1f, 0.2f));
            _target.SetStateLabelVisible(true);
            _thiefStart = new Vector3(3.8f, -0.25f, 0f);
            _thief = Person("Player Thief", "PLAYER", _thiefStart, ThiefColor, false);
            _thief.SetRiskState(false, false, Vector2.left);
            _thief.SetStateLabelVisible(false);
        }

        private void BuildAdvancedTeam()
        {
            if (_world != null)
            {
                _world.gameObject.SetActive(false);
            }
            _world = new GameObject("Labelled Placeholder World — Team Encounter").transform;
            _world.position = new Vector3(0f, -0.35f, 0f);
            _advancedEncounter = 1;
            _title = "SCENE 3B — FRIENDLY TEAM DISTRACTION";
            _objective = "Recognise an overly friendly interaction as scripted context; wait for the two risk cues, then decide to send or abort.";
            _message = "Watch: the teammate creates the distraction automatically. The player does not choose or optimise the distraction.";
            _eventLabel = "DISTRACTION: SCRIPTED";
            _phase = 10;
            _selected = -1;
            _phaseTime = 0f;

            LowFiVisuals.Area("Meeting Point", _world, new Rect(-5.8f, -2.1f, 11.6f, 4.2f), "BUSY MEETING POINT / PEOPLE PASS THROUGH", Outline);
            LowFiVisuals.Area("Greeting Zone", _world, new Rect(-1.6f, -0.9f, 3.2f, 1.8f), "OVER-FRIENDLY GREETING", new Color(0.74f, 0.46f, 0.98f, 0.9f));
            LowFiVisuals.Route("Distractor Route", _world, new Vector3(-4.2f, 0f), new Vector3(-0.7f, 0f), "TEAMMATE → GREETING");
            LowFiVisuals.Route("Rear Route", _world, new Vector3(5f, 0f), new Vector3(1.3f, 0f), "PLAYER → FROM BEHIND");

            _target = Person("Team Target", "TARGET", new Vector3(0.45f, 0f), TargetColor);
            _target.SetRiskState(true, false, Vector2.right);
            _target.SetStateLabelVisible(true);
            _distractor = Person("Friendly Teammate", "FRIENDLY\nTEAMMATE", new Vector3(-4.2f, 0f), DistractorColor, false);
            _distractor.SetRiskState(false, false, Vector2.right);
            _distractor.SetStateLabelVisible(false);
            _thiefStart = new Vector3(5f, 0f, 0f);
            _thief = Person("Player Thief", "PLAYER", _thiefStart, ThiefColor, false);
            _thief.SetRiskState(false, false, Vector2.left);
            _thief.SetStateLabelVisible(false);

            _worldEvent = LowFiVisuals.Label(
                "Scripted Event",
                _world,
                new Vector3(0f, 2.5f, 0f),
                "SCRIPTED EVENT STARTING…",
                new Color(0.86f, 0.68f, 1f, 1f),
                0.085f);
        }

        private void UpdateAdvanced()
        {
            if (_advancedEncounter == 0)
            {
                UpdateAdvancedBrush();
            }
            else
            {
                UpdateAdvancedTeam();
            }
        }

        private void UpdateAdvancedBrush()
        {
            if (_phase == 2)
            {
                _target.transform.localPosition += Vector3.right * (1.18f * Time.deltaTime);
                _thief.transform.localPosition += Vector3.left * (1.28f * Time.deltaTime);
                FaceMovement(_target, Vector2.right, true, true);
                FaceMovement(_thief, Vector2.left);
                if (Distance(_thief, _target) < 0.72f)
                {
                    _eventLabel = "LIGHT BRUSH / CONTACT (SCRIPTED)";
                    if (_worldEvent == null)
                    {
                        _worldEvent = LowFiVisuals.Label(
                            "Brush Event",
                            _world,
                            new Vector3(0f, 2.35f, 0f),
                            _eventLabel,
                            new Color(1f, 0.7f, 0.2f, 1f),
                            0.09f);
                    }
                    SetPhase(3, "A light brush masks the contact. The encounter looks different, but the two-condition decision is unchanged.");
                }
            }
            else if (_phase == 3 && _phaseTime > 0.7f)
            {
                _target.SetPhoneStolen(true);
                _thief.SetCarryingPhone(true);
                SetPhase(4, "SUCCESS. The brush-past is scenario framing, not a third core mechanic.");
            }
        }

        private void UpdateAdvancedTeam()
        {
            if (_phase == 10)
            {
                FaceMovement(_distractor, Vector2.right);
                Move(_distractor, new Vector3(-0.55f, 0f, 0f), 1.45f);
                if (Vector3.Distance(_distractor.transform.localPosition, new Vector3(-0.55f, 0f, 0f)) < 0.08f)
                {
                    _target.SetRiskState(true, true, Vector2.left);
                    _worldEvent.text = "FRIENDLY GREETING → TARGET LOOKS AWAY";
                    SetPhase(11, "The greeting reduced monitoring. Select the target; the player still controls only the approach decision.");
                }
            }
            else if (_phase == 13)
            {
                FaceMovement(_thief, Vector2.left);
                Move(_thief, _target.transform.localPosition + Vector3.right * 0.58f, 2.05f);
                if (Distance(_thief, _target) < 0.75f)
                {
                    _eventLabel = "TEAM DISTRACTION + REAR APPROACH";
                    _target.SetPhoneStolen(true);
                    _thief.SetCarryingPhone(true);
                    SetPhase(14, "SUCCESS. The team tactic was contextual and scripted; the learned judgement stayed the same.");
                }
            }
        }

        private void Move(LowFiPerson person, Vector3 destination, float speed)
        {
            person.transform.localPosition = Vector3.MoveTowards(
                person.transform.localPosition,
                destination,
                speed * Time.deltaTime);
        }

        private static float Distance(LowFiPerson first, LowFiPerson second)
        {
            return Vector3.Distance(first.transform.localPosition, second.transform.localPosition);
        }

        private static void FaceMovement(
            LowFiPerson person,
            Vector2 direction,
            bool phoneAccessible = false,
            bool monitoringReduced = false)
        {
            person.SetRiskState(phoneAccessible, monitoringReduced, direction);
        }

        private void SetPhase(int phase, string message)
        {
            _phase = phase;
            _phaseTime = 0f;
            _message = message;
        }

        private void SelectTutorialTarget()
        {
            _selected = 0;
            _target.SetSelected(true);
            SetPhase(1, "Selected. Confirm both cues, then begin the approach.");
        }

        private void SelectStationaryTarget(int index)
        {
            _selected = index;
            for (var targetIndex = 0; targetIndex < _targets.Count; targetIndex++)
            {
                _targets[targetIndex].SetSelected(targetIndex == index);
            }
            _target = _targets[index];
            SetPhase(1, "Target " + (char)('A' + index) + " selected. Check both conditions before sending.");
        }

        private void OnGUI()
        {
            BuildGuiStyles();
            var scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
            if (scale <= 0f)
            {
                return;
            }

            var previousMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            var logicalWidth = Screen.width / scale;

            GUI.Box(new Rect(28f, 22f, 1230f, 170f), GUIContent.none, _panelStyle);
            GUI.Label(new Rect(52f, 40f, 1160f, 48f), _title, _titleStyle);
            GUI.Label(new Rect(52f, 90f, 1160f, 38f), "TEACH: " + _objective, _smallStyle);
            GUI.Label(new Rect(52f, 130f, 1160f, 48f), _message, _bodyStyle);

            DrawSceneNavigation(logicalWidth);
            DrawCuePanel(logicalWidth);
            DrawActions();

            GUI.Label(
                new Rect(30f, 1038f, 1300f, 28f),
                "LOW-FI / THROWAWAY — labels are placeholders, geometry is intentional, pink = accessible phone, yellow = attention direction",
                _smallStyle);
            GUI.matrix = previousMatrix;
        }

        private void DrawSceneNavigation(float logicalWidth)
        {
            GUI.Box(new Rect(logicalWidth - 624f, 22f, 596f, 92f), GUIContent.none, _panelStyle);
            var sceneIndex = (int)_scene;
            GUI.enabled = sceneIndex > 0;
            if (GUI.Button(new Rect(logicalWidth - 604f, 42f, 150f, 52f), "← PREVIOUS", _buttonStyle))
            {
                SceneManager.LoadScene(SceneNames[sceneIndex - 1]);
            }
            GUI.enabled = true;
            if (GUI.Button(new Rect(logicalWidth - 438f, 42f, 150f, 52f), "RESTART", _buttonStyle))
            {
                SceneManager.LoadScene(SceneNames[sceneIndex]);
            }
            GUI.enabled = sceneIndex < SceneNames.Length - 1;
            if (GUI.Button(new Rect(logicalWidth - 272f, 42f, 224f, 52f), "NEXT SCENE →", _buttonStyle))
            {
                SceneManager.LoadScene(SceneNames[sceneIndex + 1]);
            }
            GUI.enabled = true;
        }

        private void DrawCuePanel(float logicalWidth)
        {
            var focus = _target;
            if (_scene == PrototypeScene.Stationary && _selected < 0)
            {
                focus = null;
            }

            GUI.Box(new Rect(logicalWidth - 472f, 132f, 444f, 214f), GUIContent.none, _panelStyle);
            GUI.Label(new Rect(logicalWidth - 446f, 150f, 380f, 35f), "CORE CHECK (SELECTED TARGET)", _smallStyle);
            if (focus == null)
            {
                GUI.Label(new Rect(logicalWidth - 446f, 202f, 380f, 80f), "No target selected", _cueStyle);
                return;
            }

            var phoneText = focus.PhoneAccessible ? "✓  PHONE ACCESSIBLE" : "×  PHONE SECURED";
            var monitoringText = focus.MonitoringReduced ? "✓  MONITORING REDUCED" : "×  MONITORING ACTIVE";
            var previousColor = GUI.color;
            GUI.color = focus.PhoneAccessible ? CueGood : CueBad;
            GUI.Label(new Rect(logicalWidth - 446f, 198f, 390f, 42f), phoneText, _cueStyle);
            GUI.color = focus.MonitoringReduced ? CueGood : CueBad;
            GUI.Label(new Rect(logicalWidth - 446f, 250f, 390f, 42f), monitoringText, _cueStyle);
            GUI.color = previousColor;
            GUI.Label(
                new Rect(logicalWidth - 446f, 300f, 390f, 26f),
                focus.PhoneAccessible && focus.MonitoringReduced ? "RISK WINDOW: OPEN" : "RISK WINDOW: CLOSED",
                _smallStyle);
        }

        private void DrawActions()
        {
            GUI.Box(new Rect(28f, 842f, 1398f, 178f), GUIContent.none, _panelStyle);
            GUI.Label(new Rect(52f, 860f, 1300f, 35f), "PLAYER ACTION", _smallStyle);

            switch (_scene)
            {
                case PrototypeScene.Tutorial:
                    DrawTutorialActions();
                    break;
                case PrototypeScene.Stationary:
                    DrawStationaryActions();
                    break;
                case PrototypeScene.Moving:
                    DrawMovingActions();
                    break;
                case PrototypeScene.Advanced:
                    DrawAdvancedActions();
                    break;
            }
        }

        private void DrawTutorialActions()
        {
            if (_phase == 0 && ActionButton(52f, "1  SELECT TARGET"))
            {
                SelectTutorialTarget();
            }
            else if (_phase == 1 && ActionButton(52f, "2  BEGIN APPROACH"))
            {
                SetPhase(2, "Approaching. Proximity is embodied by movement toward reachable distance.");
            }
            else if (_phase == 4 && ActionButton(52f, "CONTINUE TO ABORT PRACTICE"))
            {
                BeginTutorialSecondAttempt();
            }
            else if (_phase == 5 && ActionButton(52f, "BEGIN SECOND APPROACH"))
            {
                SetPhase(6, "Approaching again. Keep monitoring the two conditions.");
            }
            else if (_phase == 7 && ActionButton(52f, "ABORT / BACK AWAY", true))
            {
                SetPhase(8, "Abort chosen. Leaving without completing the steal.");
            }
            else if (_phase == 9)
            {
                GUI.Label(new Rect(52f, 916f, 850f, 54f), "✓ Complete — use NEXT SCENE for independent practice.", _cueStyle);
            }
            else
            {
                GUI.Label(new Rect(52f, 916f, 850f, 54f), "Sequence running…", _cueStyle);
            }
        }

        private void DrawStationaryActions()
        {
            if (_phase == 0)
            {
                if (GUI.Button(new Rect(52f, 914f, 240f, 64f), "SELECT A", _buttonStyle)) SelectStationaryTarget(0);
                if (GUI.Button(new Rect(310f, 914f, 240f, 64f), "SELECT B", _buttonStyle)) SelectStationaryTarget(1);
                if (GUI.Button(new Rect(568f, 914f, 240f, 64f), "SELECT C", _buttonStyle)) SelectStationaryTarget(2);
            }
            else if (_phase == 1 && ActionButton(52f, "SEND / APPROACH"))
            {
                SetPhase(2, "Approaching selected stationary target…");
            }
            else if (_phase == 3 && ActionButton(52f, "TRY ANOTHER TARGET"))
            {
                ResetStationary();
            }
            else
            {
                GUI.Label(new Rect(52f, 916f, 850f, 54f), "Approach running…", _cueStyle);
            }
        }

        private void DrawMovingActions()
        {
            if (_phase == 0 && ActionButton(52f, "SELECT WALKER"))
            {
                _selected = 0;
                _target.SetSelected(true);
                SetPhase(1, "Selected. Wait for both lines in the core check to turn green, then send.");
            }
            else if (_phase == 1 && ActionButton(52f, "SEND NOW / FOLLOW FROM BEHIND"))
            {
                SetPhase(2, "Following from behind. Watch whether the attention condition changes.");
            }
            else if (_phase == 3 && ActionButton(52f, "ABORT / DROP BACK", true))
            {
                SetPhase(5, "Abort chosen. The player drops back as monitoring returns.");
            }
            else if (_phase == 4 && ActionButton(52f, "REPLAY MOVING TARGET"))
            {
                ResetMoving();
            }
            else
            {
                GUI.Label(new Rect(52f, 916f, 950f, 54f), "Observe the moving risk window…", _cueStyle);
            }
        }

        private void DrawAdvancedActions()
        {
            if (_advancedEncounter == 0)
            {
                if (_phase == 0 && ActionButton(52f, "SELECT TARGET"))
                {
                    _selected = 0;
                    _target.SetSelected(true);
                    SetPhase(1, "Selected. The paths and contact are already part of this scripted scenario.");
                }
                else if (_phase == 1 && ActionButton(52f, "BEGIN APPROACH"))
                {
                    SetPhase(2, "Both people move. Watch the labelled brush-past at the crossing point.");
                }
                else if (_phase == 4 && ActionButton(52f, "NEXT ENCOUNTER: TEAM DISTRACTION"))
                {
                    BuildAdvancedTeam();
                }
                else
                {
                    GUI.Label(new Rect(52f, 916f, 900f, 54f), "Scripted contact sequence running…", _cueStyle);
                }
            }
            else
            {
                if (_phase == 10)
                {
                    GUI.Label(new Rect(52f, 916f, 980f, 54f), "No input yet — the teammate initiates the greeting automatically.", _cueStyle);
                }
                else if (_phase == 11 && ActionButton(52f, "SELECT TARGET"))
                {
                    _selected = 0;
                    _target.SetSelected(true);
                    SetPhase(12, "Selected while the target is engaged by the teammate. Confirm both cues.");
                }
                else if (_phase == 12 && ActionButton(52f, "SEND FROM BEHIND"))
                {
                    SetPhase(13, "Rear approach started; the friendly distraction remains scripted.");
                }
                else if (_phase == 14)
                {
                    GUI.Label(new Rect(52f, 916f, 1000f, 54f), "✓ Prototype complete — compare how the same judgement felt across all scenes.", _cueStyle);
                }
                else
                {
                    GUI.Label(new Rect(52f, 916f, 900f, 54f), "Team encounter running…", _cueStyle);
                }
            }
        }

        private bool ActionButton(float x, string label, bool danger = false)
        {
            var previousColor = GUI.color;
            if (danger)
            {
                GUI.color = new Color(1f, 0.55f, 0.35f, 1f);
            }
            var clicked = GUI.Button(new Rect(x, 914f, 510f, 64f), label, _buttonStyle);
            GUI.color = previousColor;
            return clicked;
        }

        private void BuildGuiStyles()
        {
            if (_panelStyle != null)
            {
                return;
            }

            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _panelTexture = new Texture2D(1, 1);
            _panelTexture.SetPixel(0, 0, new Color(0.055f, 0.078f, 0.1f, 0.94f));
            _panelTexture.Apply();

            _panelStyle = new GUIStyle(GUI.skin.box);
            _panelStyle.normal.background = _panelTexture;
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                font = _uiFont,
                fontSize = 31,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                font = _uiFont,
                fontSize = 22,
                wordWrap = true,
                normal = { textColor = new Color(0.88f, 0.93f, 0.96f, 1f) }
            };
            _smallStyle = new GUIStyle(_bodyStyle)
            {
                fontSize = 18,
                normal = { textColor = new Color(0.66f, 0.76f, 0.82f, 1f) }
            };
            _cueStyle = new GUIStyle(_bodyStyle)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };
            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                font = _uiFont,
                fontSize = 21,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }

        private void OnDestroy()
        {
            if (_panelTexture != null)
            {
                Destroy(_panelTexture);
            }
        }
    }
}
