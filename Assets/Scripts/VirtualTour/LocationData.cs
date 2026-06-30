using UnityEngine;

[CreateAssetMenu(fileName = "Location", menuName = "Virtual Tour/Location")]
public class LocationData : ScriptableObject
{
    public string locationName;
    [TextArea(3, 5)] public string description;
    public Texture2D panoramaImage;
    public AudioClip ambientAudio;
    public Color ambientLight = Color.white;
    public HotspotLink[] hotspots;
    public Sprite thumbnail;

    [System.Serializable]
    public class HotspotLink
    {
        public LocationData targetLocation;
        public Vector3 direction;
        public string label;
        public Color gizmoColor = Color.yellow;
    }
}
