using System;
using System.IO;
using System.Threading;
using CameraControl.Devices;
using CameraControl.Devices.Classes;

public class OpenCanonService : IDisposable
{
    private ICameraDevice _camera;
    private readonly DeviceManager _manager;
    private string _lastDownloadedPath;

    public OpenCanonService()
    {
        _manager = new DeviceManager();
        // Automatically find and connect to the camera
        _manager.CameraSelected += (oldCam, newCam) => _camera = newCam;
        _manager.ConnectToCamera();
    }

    public string TakePicture()
    {
        if (_camera == null)
            throw new Exception("No Canon camera found via USB.");

        // Ensure we are saving to the computer (Host)
        _camera.WriteSetting(PropertyId.SaveTo, (int)SaveTo.Host);

        // Subscribe to the finish event
        using var waitHandle = new AutoResetEvent(false);
        
        _manager.PhotoCaptured += (sender, eventArgs) => 
        {
            // eventArgs.EventArgs contains the file path or stream
            _lastDownloadedPath = eventArgs.CameraDevice.GetFilePath(eventArgs.EventArgs);
            waitHandle.Set();
        };

        // Capture!
        _camera.CapturePhoto();

        // Wait up to 10 seconds for the transfer to finish
        if (!waitHandle.WaitOne(10000))
            throw new TimeoutException("Camera timed out during capture.");

        return _lastDownloadedPath;
    }

    public void Dispose()
    {
        _camera?.Close();
        _manager.CloseAll();
    }
}
