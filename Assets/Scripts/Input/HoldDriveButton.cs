using UnityEngine;
using UnityEngine.EventSystems;
using BadassRacing.CameraSystem;

namespace BadassRacing.Input
{
    /// <summary>Pointer down/up adapter used by the runtime-generated mobile HUD.</summary>
    public sealed class HoldDriveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public enum ButtonAction { Accelerate, Reverse, Left, Right, Brake, Handbrake, Nitro, RearView }
        [SerializeField] private ButtonAction action;
        [SerializeField] private MobileDriveInput driveInput;
        [SerializeField] private RacingCameraController cameraController;

        public void Configure(ButtonAction buttonAction, MobileDriveInput input, RacingCameraController camera)
        {
            action = buttonAction; driveInput = input; cameraController = camera;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (driveInput == null) return;
            switch (action)
            {
                case ButtonAction.Accelerate: driveInput.PressAccelerator(); break;
                case ButtonAction.Reverse: driveInput.PressReverse(); break;
                case ButtonAction.Left: driveInput.PressLeft(); break;
                case ButtonAction.Right: driveInput.PressRight(); break;
                case ButtonAction.Brake: driveInput.SetBrakeHeld(true); break;
                case ButtonAction.Handbrake: driveInput.SetHandbrakeHeld(true); break;
                case ButtonAction.Nitro: driveInput.SetNitroHeld(true); break;
                case ButtonAction.RearView: if (cameraController != null) cameraController.SetRearView(true); break;
            }
        }

        public void OnPointerUp(PointerEventData eventData) => Release();
        public void OnPointerExit(PointerEventData eventData) => Release();

        private void Release()
        {
            if (driveInput == null) return;
            switch (action)
            {
                case ButtonAction.Accelerate: driveInput.ReleaseAccelerator(); break;
                case ButtonAction.Reverse: driveInput.ReleaseReverse(); break;
                case ButtonAction.Left:
                case ButtonAction.Right: driveInput.ReleaseSteering(); break;
                case ButtonAction.Brake: driveInput.SetBrakeHeld(false); break;
                case ButtonAction.Handbrake: driveInput.SetHandbrakeHeld(false); break;
                case ButtonAction.Nitro: driveInput.SetNitroHeld(false); break;
                case ButtonAction.RearView: if (cameraController != null) cameraController.SetRearView(false); break;
            }
        }
    }
}