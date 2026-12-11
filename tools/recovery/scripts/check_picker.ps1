$ErrorActionPreference = 'Stop'
$scripts = Join-Path $PSScriptRoot '../../../unity-project/Assets/Recovered/Scripts/CSharp'
$source = "using UnityEngine;`n"
foreach ($name in 'MouseInteraction.cs', 'GuiEvent.cs', 'Picker3D.cs') {
    $code = [IO.File]::ReadAllText((Join-Path $scripts $name))
    $source += $code.Replace('using UnityEngine;', '') + "`n"
}
# The actual generated Picker3D runs against a controlled frame of input and a
# single raycast target. Real scene camera/layer/collider tests run in the player.
$source += @'
namespace UnityEngine
{
    public class MonoBehaviour {}
    public class GameObject {}
    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x=x; this.y=y; this.z=z; }
        public static Vector3 operator -(Vector3 a, Vector3 b) { return new Vector3(a.x-b.x,a.y-b.y,a.z-b.z); }
        public void Normalize() {}
    }
    public class Transform { public GameObject gameObject = new GameObject(); public Vector3 forward; }
    public class Camera
    {
        public static Camera main = new Camera();
        public Transform transform = new Transform();
        public bool orthographic = true;
        public Vector3 ScreenToWorldPoint(Vector3 p) { return p; }
    }
    public class Input
    {
        public static bool down, up;
        public static Vector3 mousePosition;
        public static bool GetMouseButtonDown(int i) { return down; }
        public static bool GetMouseButtonUp(int i) { return up; }
    }
    public struct RaycastHit { public Transform transform; }
    public class Physics
    {
        public static bool hits = true;
        public static Transform target = new Transform();
        public static bool Raycast(Vector3 p, Vector3 v, out RaycastHit hit, float d, int mask)
        {
            hit = new RaycastHit { transform = target };
            return hits;
        }
    }
}
'@
Add-Type -TypeDefinition $source
$picker = [Picker3D]::new()
$flags = [Reflection.BindingFlags]'Instance,NonPublic'
foreach ($name in 'Awake', 'Start') {
    $null = [Picker3D].GetMethod($name, $flags).Invoke($picker, @())
}
function Check-Frame($down, $up, $hit, $expected, $dragging) {
    [UnityEngine.Input]::down = $down
    [UnityEngine.Input]::up = $up
    [UnityEngine.Physics]::hits = $hit
    $null = [Picker3D].GetMethod('Update', $flags).Invoke($picker, @())
    $event = [Picker3D]::GetLastEvent(27, $true)
    if ([string]$event.type -ne $expected -or [Picker3D].GetField('_dragging', $flags).GetValue($picker) -ne $dragging) {
        throw "Unexpected picker event or drag state for down=$down up=$up hit=$hit"
    }
}
Check-Frame $false $false $true 'MouseOver' $false
Check-Frame $true  $false $true 'MouseDown' $true
Check-Frame $false $false $true ''          $true
Check-Frame $false $true  $true 'MouseUp'   $false
Check-Frame $true  $true  $true 'MouseUp'   $false
Check-Frame $true  $false $true 'MouseDown' $true
Check-Frame $true  $true  $false ''         $false
Write-Output 'PASS: seven picker frames, including same-frame release on a target and on a miss.'
