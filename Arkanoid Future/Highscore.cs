using System.IO;
using System.Text.Json;

public class Highscore {
    public int Score { get; set; }

    public static void Save(int score) {
        var data = new Highscore { Score = score };
        File.WriteAllText("highscore.json", JsonSerializer.Serialize(data));
    }

    public static int Load() {
        if (!File.Exists("highscore.json")) return 0;
        var json = File.ReadAllText("highscore.json");
        return JsonSerializer.Deserialize<Highscore>(json).Score;
    }
}