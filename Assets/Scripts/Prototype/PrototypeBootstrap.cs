using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BadassRacing.CameraSystem;
using BadassRacing.Input;
using BadassRacing.Multiplayer;
using BadassRacing.Race;
using BadassRacing.Vehicle;

namespace BadassRacing.Prototype
{
    /// <summary>
    /// Creates a self-contained greybox circuit, vehicle, camera and touch HUD.
    /// Replace generated primitives with authored assets as the project matures.
    /// </summary>
    public sealed class PrototypeBootstrap : MonoBehaviour
    {
        private const int TrackSegments = 72;
        private const float TrackRadiusX = 35f;
        private const float TrackRadiusZ = 24f;
        private const float TrackWidth = 10f;

        private void Start()
        {
            CreateLightingAndGround();
            RaceManager race = gameObject.AddComponent<RaceManager>();
            CreateTrack(race);
            ArcadeCarController car = CreateCar();
            RacingCameraController cameraController = CreateCamera(car.transform);
            MobileDriveInput driveInput = gameObject.AddComponent<MobileDriveInput>();
            driveInput.Configure(car);
            CreateHud(driveInput, cameraController);
            race.BeginRace();
        }

        private static void CreateLightingAndGround()
        {
            RenderSettings.ambientLight = new Color(0.48f, 0.50f, 0.55f);
            GameObject sun = new GameObject("Prototype Sun");
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Grass Field";
            ground.transform.position = new Vector3(0f, -0.08f, 0f);
            ground.transform.localScale = new Vector3(12f, 1f, 10f);
            ground.GetComponent<Renderer>().material = MakeMaterial(new Color(0.12f, 0.30f, 0.16f));
        }

        private static void CreateTrack(RaceManager race)
        {
            GameObject track = new GameObject("Greybox Circuit");
            MeshFilter filter = track.AddComponent<MeshFilter>();
            MeshRenderer renderer = track.AddComponent<MeshRenderer>();
            MeshCollider collider = track.AddComponent<MeshCollider>();
            Mesh mesh = new Mesh { name = "Oval Circuit Mesh" };
            Vector3[] vertices = new Vector3[TrackSegments * 2];
            int[] triangles = new int[TrackSegments * 6];
            for (int i = 0; i < TrackSegments; i++)
            {
                float angle = i * Mathf.PI * 2f / TrackSegments;
                Vector3 center = new Vector3(Mathf.Cos(angle) * TrackRadiusX, 0f, Mathf.Sin(angle) * TrackRadiusZ);
                Vector3 normal = new Vector3(Mathf.Cos(angle) / TrackRadiusX, 0f, Mathf.Sin(angle) / TrackRadiusZ).normalized;
                vertices[i * 2] = center + normal * (TrackWidth * 0.5f);
                vertices[i * 2 + 1] = center - normal * (TrackWidth * 0.5f);
                int next = (i + 1) % TrackSegments;
                int t = i * 6;
                triangles[t] = i * 2; triangles[t + 1] = next * 2; triangles[t + 2] = i * 2 + 1;
                triangles[t + 3] = i * 2 + 1; triangles[t + 4] = next * 2; triangles[t + 5] = next * 2 + 1;
            }
            mesh.vertices = vertices; mesh.triangles = triangles; mesh.RecalculateNormals(); mesh.RecalculateBounds();
            filter.sharedMesh = mesh;
            collider.sharedMesh = mesh;
            renderer.material = MakeMaterial(new Color(0.16f, 0.17f, 0.19f));

            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI * 0.5f;
                Vector3 position = new Vector3(Mathf.Cos(angle) * TrackRadiusX, 0.3f, Mathf.Sin(angle) * TrackRadiusZ);
                Vector3 tangent = new Vector3(-Mathf.Sin(angle) * TrackRadiusX, 0f, Mathf.Cos(angle) * TrackRadiusZ).normalized;
                GameObject checkpoint = new GameObject("Checkpoint " + (i + 1));
                checkpoint.transform.position = position;
                checkpoint.transform.rotation = Quaternion.LookRotation(tangent);
                BoxCollider trigger = checkpoint.AddComponent<BoxCollider>();
                trigger.isTrigger = true;
                trigger.size = new Vector3(TrackWidth, 3f, 1.5f);
                checkpoint.AddComponent<RaceCheckpoint>().Configure(race, i);
            }
        }

        private static ArcadeCarController CreateCar()
        {
            GameObject car = new GameObject("Player Car");
            car.transform.position = new Vector3(TrackRadiusX, 0.85f, 0f);
            car.transform.rotation = Quaternion.LookRotation(Vector3.forward);
            Rigidbody body = car.AddComponent<Rigidbody>();
            body.mass = 1300f;
            body.drag = 0.02f;
            body.angularDrag = 0.8f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chassis.name = "Body";
            chassis.transform.SetParent(car.transform, false);
            chassis.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            chassis.transform.localScale = new Vector3(1.85f, 0.65f, 4.1f);
            chassis.GetComponent<Renderer>().material = MakeMaterial(new Color(0.72f, 0.08f, 0.12f));

            WheelCollider[] wheels = new WheelCollider[4];
            Transform[] visuals = new Transform[4];
            Vector3[] positions =
            {
                new Vector3(-0.88f, -0.12f, 1.28f), new Vector3(0.88f, -0.12f, 1.28f),
                new Vector3(-0.88f, -0.12f, -1.28f), new Vector3(0.88f, -0.12f, -1.28f)
            };
            for (int i = 0; i < 4; i++)
            {
                GameObject wheelObject = new GameObject("WheelCollider " + i);
                wheelObject.transform.SetParent(car.transform, false);
                wheelObject.transform.localPosition = positions[i];
                WheelCollider wheel = wheelObject.AddComponent<WheelCollider>();
                wheel.radius = 0.36f;
                wheel.mass = 20f;
                wheel.suspensionDistance = 0.22f;
                JointSpring spring = wheel.suspensionSpring;
                spring.spring = 35000f;
                spring.damper = 4500f;
                spring.targetPosition = 0.5f;
                wheel.suspensionSpring = spring;
                wheel.forwardFriction = MakeFriction(1.25f, 0.8f);
                wheel.sidewaysFriction = MakeFriction(1.45f, 0.85f);
                wheels[i] = wheel;

                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.name = "Wheel Visual " + i;
                visual.transform.SetParent(car.transform, false);
                visual.transform.localPosition = positions[i];
                visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                visual.transform.localScale = new Vector3(0.72f, 0.18f, 0.72f);
                visual.GetComponent<Renderer>().material = MakeMaterial(new Color(0.035f, 0.035f, 0.04f));
                Object.Destroy(visual.GetComponent<Collider>());
                visuals[i] = visual.transform;
            }
            ArcadeCarController controller = car.AddComponent<ArcadeCarController>();
            controller.ConfigureWheels(wheels[0], wheels[1], wheels[2], wheels[3],
                visuals[0], visuals[1], visuals[2], visuals[3]);
            return controller;
        }

        private static WheelFrictionCurve MakeFriction(float extremum, float asymptote)
        {
            return new WheelFrictionCurve
            {
                extremumSlip = 0.4f, extremumValue = extremum,
                asymptoteSlip = 0.8f, asymptoteValue = asymptote, stiffness = 1f
            };
        }

        private static RacingCameraController CreateCamera(Transform target)
        {
            GameObject cameraObject = new GameObject("Racing Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 68f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 500f;
            cameraObject.AddComponent<AudioListener>();
            RacingCameraController controller = cameraObject.AddComponent<RacingCameraController>();
            controller.ConfigureTarget(target);
            cameraObject.transform.position = target.position + new Vector3(0f, 3f, -8f);
            cameraObject.transform.LookAt(target.position + Vector3.forward * 5f);
            return controller;
        }

        private static void CreateHud(MobileDriveInput input, RacingCameraController camera)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            GameObject canvasObject = new GameObject("Mobile HUD");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObject.AddComponent<GraphicRaycaster>();

            AddHoldButton(canvas.transform, "LEFT", HoldDriveButton.ButtonAction.Left, input, camera,
                new Vector2(0f, 0f), new Vector2(0.04f, 0.06f), new Vector2(0.13f, 0.18f));
            AddHoldButton(canvas.transform, "RIGHT", HoldDriveButton.ButtonAction.Right, input, camera,
                new Vector2(0f, 0f), new Vector2(0.18f, 0.06f), new Vector2(0.13f, 0.18f));
            AddHoldButton(canvas.transform, "BRAKE", HoldDriveButton.ButtonAction.Brake, input, camera,
                new Vector2(1f, 0f), new Vector2(-0.19f, 0.06f), new Vector2(0.13f, 0.18f));
            AddHoldButton(canvas.transform, "GAS", HoldDriveButton.ButtonAction.Accelerate, input, camera,
                new Vector2(1f, 0f), new Vector2(-0.04f, 0.06f), new Vector2(0.13f, 0.18f));
            AddHoldButton(canvas.transform, "DRIFT", HoldDriveButton.ButtonAction.Handbrake, input, camera,
                new Vector2(1f, 0f), new Vector2(-0.34f, 0.06f), new Vector2(0.12f, 0.14f));
            AddHoldButton(canvas.transform, "NITRO", HoldDriveButton.ButtonAction.Nitro, input, camera,
                new Vector2(1f, 0f), new Vector2(-0.34f, 0.22f), new Vector2(0.12f, 0.14f));
            AddHoldButton(canvas.transform, "LOOK BACK", HoldDriveButton.ButtonAction.RearView, input, camera,
                new Vector2(0.5f, 1f), new Vector2(0f, -0.12f), new Vector2(0.12f, 0.09f));

            GameObject cameraButton = CreateUiButton(canvas.transform, "CAMERA", new Vector2(1f, 1f),
                new Vector2(-0.12f, -0.12f), new Vector2(0.12f, 0.09f));
            cameraButton.AddComponent<Button>().onClick.AddListener(camera.CycleView);
        }

        private static void AddHoldButton(Transform parent, string label, HoldDriveButton.ButtonAction action,
            MobileDriveInput input, RacingCameraController camera, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            GameObject button = CreateUiButton(parent, label, anchor, offset, size);
            button.AddComponent<HoldDriveButton>().Configure(action, input, camera);
        }

        private static GameObject CreateUiButton(Transform parent, string label, Vector2 anchor,
            Vector2 offset, Vector2 size)
        {
            GameObject button = new GameObject(label + " Button");
            button.transform.SetParent(parent, false);
            RectTransform rect = button.AddComponent<RectTransform>();
            rect.anchorMin = anchor; rect.anchorMax = anchor;
            rect.anchoredPosition = new Vector2(offset.x * 1920f, offset.y * 1080f);
            rect.sizeDelta = new Vector2(size.x * 1920f, size.y * 1080f);
            Image image = button.AddComponent<Image>();
            image.color = new Color(0.08f, 0.09f, 0.12f, 0.78f);
            Text text = new GameObject("Label").AddComponent<Text>();
            text.transform.SetParent(button.transform, false);
            text.rectTransform.anchorMin = Vector2.zero; text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = Vector2.zero; text.rectTransform.offsetMax = Vector2.zero;
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 26;
            text.fontStyle = FontStyle.Bold;
            text.raycastTarget = false;
            return button;
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}