// Boosters are switched off for now; remove this comment block to bring them back.
/*
using UnityEngine;

// Crane booster rig. Pick(pipe): jumps to `height` above the pipe, lowers until its trigger touches
// that pipe, carries it back up to the start height and destroys it there.
// Needs a trigger Collider on the crane (the hook/magnet); a trigger fires only if the crane
// or the pipe also has a Rigidbody (kinematic is fine).
public class Crane : MonoBehaviour
{
    public float moveSpeed = 20f;
    public float height = 35f; // start/end height above the picked pipe

    enum State { Idle, Lowering, Raising }
    State state;
    Pipeline target;
    float topY;

    public bool Busy => state != State.Idle;

    

    public bool Pick(Pipeline pipe)
    {
        if (Busy || !pipe.TakeFromGrid()) return false;
        target = pipe;
        topY = pipe.transform.position.y + height;
        transform.position = new Vector3(pipe.transform.position.x, topY, pipe.transform.position.z);
        state = State.Lowering;
        return true;
    }

    void Update()
    {
        if (state == State.Lowering)
        {
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;
        }
        else if (state == State.Raising)
        {
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;
            if (transform.position.y >= topY)
            {
                if (target) Destroy(target.gameObject);
                target = null;
                state = State.Idle;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Only the pipe we came for; passing other pipes on the way down is ignored.
        if (state != State.Lowering || target == null || other.GetComponentInParent<Pipeline>() != target) return;
        other.gameObject.GetComponent<Rigidbody>().useGravity = false;
        target.transform.SetParent(transform, true);
        state = State.Raising;
    }
}
*/
