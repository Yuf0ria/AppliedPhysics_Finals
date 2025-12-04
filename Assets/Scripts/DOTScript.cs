using TMPro;
using UnityEngine;

public class DOTScript : MonoBehaviour
{
    public Transform player;
    public float FOV = 45f, speed = 1.0f; //speed for rotation, I'm putting it here as well
    //Text
    public TMP_Text DirText;

    //field of view
    void Update()
    {
        //direction front
        EnemyDir();
        //ChecksDIR
        FieldOfView();
    }
    private void OnDrawGizmos()
    {
        if (player == null) return;
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward
        * 3);
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, player.position);
        // FOV cone lines
        Gizmos.color = Color.yellow;
        Quaternion leftRot = Quaternion.Euler(0, -FOV, 0);
        Quaternion rightRot = Quaternion.Euler(0, FOV, 0);
        Gizmos.DrawLine(transform.position, transform.position + leftRot *
        transform.forward * 3);
        Gizmos.DrawLine(transform.position, transform.position + rightRot *
        transform.forward * 3);
    }

    public void EnemyDir()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized; //target distance between enemy and player
        float dot = Vector3.Dot(transform.forward, toPlayer);
        if(dot > 0)
        {
            //front
            DirText.text = "Player is in Front!";
            //should move towards or follow player
            float singleStep = speed * Time.deltaTime;
            Vector3 newDir = Vector3.RotateTowards(transform.forward, toPlayer, singleStep, 0.0f);
            transform.rotation = Quaternion.LookRotation(newDir);
        }
        else if (dot < 0)
        {
            DirText.text = "Player is at the Back!";
        }
    }
    public void FieldOfView()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.forward, toPlayer);
        float threshold = Mathf.Cos(FOV * Mathf.Deg2Rad);
        if (dot > threshold)
        Debug.Log("Player is INSIDE the field of view.");
        else
        Debug.Log("Player is OUTSIDE the field of view.");
    }

}
