using UnityEngine;

/// <summary>
/// Procedurally generates a 3D character model inspired by Hiro
/// This is a placeholder - replace with actual 3D model when available
/// </summary>
public class CharacterModelGenerator : MonoBehaviour
{
    public static GameObject CreateHiroCharacter()
    {
        GameObject character = new GameObject("Hiro");
        
        // Body (main torso)
        GameObject body = CreateCapsule("Body", Vector3.zero, Vector3.one * 0.6f);
        body.transform.parent = character.transform;
        body.GetComponent<Renderer>().material.color = new Color(0.1f, 0.1f, 0.1f); // Dark black
        
        // Head
        GameObject head = CreateSphere("Head", Vector3.up * 1.2f, 0.4f);
        head.transform.parent = character.transform;
        head.GetComponent<Renderer>().material.color = new Color(0.3f, 0.2f, 0.2f); // Skin tone
        
        // Hair (Red spiky)
        GameObject hair = CreateSphere("Hair", Vector3.up * 1.5f, 0.45f);
        hair.transform.parent = character.transform;
        Material hairMat = new Material(Shader.Find("Standard"));
        hairMat.color = new Color(0.8f, 0.1f, 0.1f); // Red
        hair.GetComponent<Renderer>().material = hairMat;
        
        // Eyes (simple)
        GameObject leftEye = CreateSphere("LeftEye", new Vector3(-0.1f, 1.35f, 0.35f), 0.1f);
        leftEye.transform.parent = character.transform;
        leftEye.GetComponent<Renderer>().material.color = new Color(0.9f, 0.1f, 0.1f); // Red eyes
        
        GameObject rightEye = CreateSphere("RightEye", new Vector3(0.1f, 1.35f, 0.35f), 0.1f);
        rightEye.transform.parent = character.transform;
        rightEye.GetComponent<Renderer>().material.color = new Color(0.9f, 0.1f, 0.1f); // Red eyes
        
        // Arms
        GameObject leftArm = CreateCapsule("LeftArm", new Vector3(-0.5f, 0.8f, 0), new Vector3(0.25f, 0.5f, 0.25f));
        leftArm.transform.parent = character.transform;
        leftArm.GetComponent<Renderer>().material.color = new Color(0.3f, 0.2f, 0.2f);
        
        GameObject rightArm = CreateCapsule("RightArm", new Vector3(0.5f, 0.8f, 0), new Vector3(0.25f, 0.5f, 0.25f));
        rightArm.transform.parent = character.transform;
        rightArm.GetComponent<Renderer>().material.color = new Color(0.3f, 0.2f, 0.2f);
        
        // Legs
        GameObject leftLeg = CreateCapsule("LeftLeg", new Vector3(-0.2f, -0.8f, 0), new Vector3(0.2f, 0.6f, 0.2f));
        leftLeg.transform.parent = character.transform;
        leftLeg.GetComponent<Renderer>().material.color = new Color(0.1f, 0.1f, 0.1f);
        
        GameObject rightLeg = CreateCapsule("RightLeg", new Vector3(0.2f, -0.8f, 0), new Vector3(0.2f, 0.6f, 0.2f));
        rightLeg.transform.parent = character.transform;
        rightLeg.GetComponent<Renderer>().material.color = new Color(0.1f, 0.1f, 0.1f);
        
        // Add Rigidbody
        Rigidbody rb = character.AddComponent<Rigidbody>();
        rb.mass = 80f;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        
        // Add collider
        CapsuleCollider cc = character.AddComponent<CapsuleCollider>();
        cc.height = 2f;
        cc.center = Vector3.up;
        
        // Add layer for ground detection
        character.layer = LayerMask.NameToLayer("Default");
        
        return character;
    }
    
    private static GameObject CreateSphere(string name, Vector3 position, float radius)
    {
        GameObject sphere = new GameObject(name);
        sphere.transform.localPosition = position;
        
        MeshFilter mf = sphere.AddComponent<MeshFilter>();
        mf.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        
        MeshRenderer mr = sphere.AddComponent<MeshRenderer>();
        mr.material = new Material(Shader.Find("Standard"));
        
        sphere.transform.localScale = Vector3.one * radius * 2f;
        
        return sphere;
    }
    
    private static GameObject CreateCapsule(string name, Vector3 position, Vector3 scale)
    {
        GameObject capsule = new GameObject(name);
        capsule.transform.localPosition = position;
        capsule.transform.localScale = scale;
        
        MeshFilter mf = capsule.AddComponent<MeshFilter>();
        mf.mesh = Resources.GetBuiltinResource<Mesh>("Capsule.fbx");
        
        MeshRenderer mr = capsule.AddComponent<MeshRenderer>();
        mr.material = new Material(Shader.Find("Standard"));
        
        return capsule;
    }
}
