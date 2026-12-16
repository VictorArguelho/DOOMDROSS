using System.Linq;
using UnityEngine;

public class Debug : Singleton<Debug>
{
    [SerializeField] private GunConfig[] _guns;
    [SerializeField] private MeleeConfig[] _melee;

    private static readonly string[] COMMANDS =
    {
        "spawnweapon",
        "spawnenemy",
        "addammo",

        "opendoors",
        "nextfloor",
        "backfloor"
    };

    public static string Execute(string command)
    {
        string[] args = command.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

        if (args.Length == 0)
            return "Nenhum comando informado.";

        if (!ExecuteCommand(args[0], args, out var response))
            return "Comando inválido.";

        return response;
    }

    private static bool ExecuteCommand(string command, string[] args, out string response)
    {
        response = "";

        if (!COMMANDS.Contains(command))
            return false;

        switch (command)
        {
            case "spawnweapon":
                return ExecuteSpawnWeapon(args, out response);
            case "addammo":
                return ExecuteAddAmmo(args, out response);
            case "spawnenemy":
                return ExecuteSpawnEnemy(args, out response);
            case "opendoors":
                return ExecuteOpenDoors(args, out response);
            case "nextfloor":
                return ExecuteNextFloor(args, out response);
            case "backfloor":
                return ExecuteBackFloor(args, out response);
        }

        return false;
    }

    private static bool ExecuteSpawnWeapon(string[] args, out string response)
    {
        response = "";

        if (args.Length != 4)
            return false;

        if (!WeaponCodeExtensions.TryParse(args[1], out WeaponCode weaponCode))
        {
            response = "Código de arma não reconhecido.";
            return true;
        }

        if (weaponCode == WeaponCode.None)
        {
            response = "Não é possível spawnar uma arma sem código.";
            return true;
        }

        if (!int.TryParse(args[2], out int x) || !int.TryParse(args[3], out int y))
        {
            response = "Os argumentos de distancia do player devem ser valores inteiros.";
            return true;
        }

        var weaponType = weaponCode.ToWeaponTypeCode();

        if (weaponType == WeaponTypeCode.Gun)
        {
            var config = Instance._guns.FirstOrDefault(
                con => con.WeaponConfig.WeaponCode == weaponCode
            );

            if (config == null)
            {
                response = "Configuração da arma não encontrada.";
                return true;
            }

            WeaponSpawner.SpawnGun(
                config,
                Player.Instance.transform.position + new Vector3(x, y)
            );
        }

        if (weaponType == WeaponTypeCode.Melee)
        {
            var config = Instance._melee.FirstOrDefault(
                con => con.WeaponConfig.WeaponCode == weaponCode
            );

            if (config == null)
            {
                response = "Configuração do melee não encontrada.";
                return true;
            }

            WeaponSpawner.SpawnMelee(
                config,
                Player.Instance.transform.position + new Vector3(x, y)
            );
        }

        response = $"Uma arma do tipo {weaponCode} foi spawnada a uma distancia X:{x} Y:{y} do player.";
        return true;
    }

    private static bool ExecuteAddAmmo(string[] args, out string response)
    {
        response = "";

        if (args.Length != 3)
            return false;

        if (!ProjectileCodeExtensions.TryParse(args[1], out ProjectileCode projectileCode))
        {
            response = "Código de projétil não reconhecido.";
            return true;
        }

        if (projectileCode == ProjectileCode.Shuriken ||
            projectileCode == ProjectileCode.Rock ||
            projectileCode == ProjectileCode.Kunai ||
            projectileCode == ProjectileCode.Knife ||
            projectileCode == ProjectileCode.Chinelo)
        {
            response = $"{projectileCode} não é munição.";
            return true;
        }

        if (!int.TryParse(args[2], out int amount))
        {
            response = "A quantidade de munição deve ser um valor inteiro.";
            return true;
        }

        Player.Combat.AddAmmo(projectileCode, amount);

        response = $"{amount} unidades de munição do tipo {projectileCode} adicionadas.";
        return true;
    }

    private static bool ExecuteSpawnEnemy(string[] args, out string response)
    {
        response = "";

        if (args.Length != 4)
            return false;

        if (!EnemyCodeExtensions.TryParse(args[1], out EnemyCode enemyCode))
        {
            response = "Código de inimigo não reconhecido.";
            return true;
        }

        if (!int.TryParse(args[2], out int x) || !int.TryParse(args[3], out int y))
        {
            response = "Os argumentos de distancia do player devem ser valores inteiros.";
            return true;
        }

        EnemySpawner.SpawnEnemy(
            enemyCode,
            Player.Instance.transform.position + new Vector3(x, y),
            out var enemy
        );

        response = $"Um inimigo do tipo {enemyCode} foi spawnado a uma distancia X:{x} Y:{y} do player.";
        return true;
    }

    private static bool ExecuteOpenDoors(string[] args, out string response)
    {
        response = "";

        if (args.Length != 1)
            return false;

        MapManager.OpenDoors();
        response = "As portas da sala atual foram abertas.";
        return true;
    }

    private static bool ExecuteNextFloor(string[] args, out string response)
    {
        response = "";

        if (args.Length != 1)
            return false;

        int currentFloor = MapManager.CurrentFloor;

        MapManager.NextFloor();

        if (MapManager.CurrentFloor == currentFloor)
        {
            response = "Você já está no último andar.";
            return true;
        }

        response = $"Avançou para o andar {MapManager.CurrentFloor + 1}.";
        return true;
    }

    private static bool ExecuteBackFloor(string[] args, out string response)
    {
        response = "";

        if (args.Length != 1)
            return false;

        int currentFloor = MapManager.CurrentFloor;

        MapManager.BackFloor();

        if (MapManager.CurrentFloor == currentFloor)
        {
            response = "Você já está no primeiro andar.";
            return true;
        }

        response = $"Retornou para o andar {MapManager.CurrentFloor + 1}.";
        return true;
    }
}