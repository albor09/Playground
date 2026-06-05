using System.IO;
using UnityEngine;

public class CameraScreenshoter : MonoBehaviour
{
    public Camera targetCamera; // Assign the camera you want to use for the screenshot
    public int resWidth = 1920;
    public int resHeight = 1080;

    public void TakeTransparentScreenshot()
    {
        // Store the original camera settings
        CameraClearFlags originalClearFlags = targetCamera.clearFlags;
        Color originalBackgroundColor = targetCamera.backgroundColor;

        // Set camera for transparent rendering
        targetCamera.clearFlags = CameraClearFlags.SolidColor;
        targetCamera.backgroundColor = Color.clear; // Alpha set to 0

        // Create a render texture and assign it to the camera
        RenderTexture rt = new RenderTexture(resWidth, resHeight, 24, RenderTextureFormat.ARGB32);
        targetCamera.targetTexture = rt;

        // Render the camera view
        targetCamera.Render();

        // Read pixels from the render texture
        RenderTexture.active = rt;
        Texture2D screenShot = new Texture2D(resWidth, resHeight, TextureFormat.ARGB32, false);
        screenShot.ReadPixels(new Rect(0, 0, resWidth, resHeight), 0, 0);
        screenShot.Apply();

        // Encode to PNG and save to file
        byte[] bytes = screenShot.EncodeToPNG();
        string filename = ScreenShotName(resWidth, resHeight);
        File.WriteAllBytes(filename, bytes);

        Debug.Log($"Took transparent screenshot to: {filename}");

        // Restore original camera settings
        targetCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);
        Destroy(screenShot);

        targetCamera.clearFlags = originalClearFlags;
        targetCamera.backgroundColor = originalBackgroundColor;
    }

    private string ScreenShotName(int width, int height)
    {
        return string.Format("{0}/transparent_screen_{1}x{2}_{3}.png",
                             Application.dataPath,
                             width, height,
                             System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
    }

    // Example usage (e.g., call from a UI button or key press)
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeTransparentScreenshot();
        }
    }
}
