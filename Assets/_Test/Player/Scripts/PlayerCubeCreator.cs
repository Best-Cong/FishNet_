using FishNet.Object;
using UnityEngine;

public class PlayerCubeCreator : NetworkBehaviour
{
    public NetworkObject CubePrefab;

    private void Update()
    {
        // Only the local player object should perform these actions.
        if (!IsOwner)
            return;

        if (Input.GetButtonDown("Fire1"))
            SpawnCube();
    }

    // Chúng ta đang sử dụng ServerRPC ở đây vì máy chủ cần thực hiện việc tạo tất cả các đối tượng mạng.
    [ServerRpc]
    private void SpawnCube()
    {
        NetworkObject obj = Instantiate(CubePrefab, transform.position, Quaternion.identity);
        Spawn(obj); // Phím tắt NetworkBehaviour cho ServerManager.Spawn(obj);
    }
}
