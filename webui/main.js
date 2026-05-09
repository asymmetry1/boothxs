import axios from 'axios';

const video = document.getElementById('webcam');
const btn = document.getElementById('capture');
let currentStream = null;

// Function to start the camera
const startCamera = async () => {
  try {
    const stream = await navigator.mediaDevices.getUserMedia({ video: true, audio: false });
    video.srcObject = stream;
    currentStream = stream;
  } catch (err) {
    console.error("Error accessing camera: ", err);
  }
};

// Function to stop the camera tracks
const stopCamera = () => {
  if (currentStream) {
    currentStream.getTracks().forEach(track => track.stop());
    video.srcObject = null;
    currentStream = null;
  }
};

btn.addEventListener('click', async () => {
  btn.disabled = true; // Prevent double clicks

  // 1. Release the hardware for .NET
  stopCamera();

  try {
    // 2. Small delay to let the OS finalize the device release
    await new Promise(resolve => setTimeout(resolve, 500));

    const response = await axios.get('http://localhost:3000/api-call');
    console.log("Photo Captured:", response.data);
  } catch (error) {
    console.error("Capture failed:", error);
  } finally {
    // 3. Re-acquire the camera for live preview
    await startCamera();
    btn.disabled = false;
  }
});

// Initial start
startCamera();
