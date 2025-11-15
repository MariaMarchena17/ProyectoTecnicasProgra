using System.Text.Json;


namespace FileHandler
{

    public interface IDataHandler<T>
    {
        bool SaveData(List<T> data, string fileName);
        List<T> LoadData(string fileName);
    }

    public class JsonHandler<T> : IDataHandler<T>
    {
        public bool SaveData(List<T> data, string fileName)
        {
            if (data == null || data.Count == 0 || string.IsNullOrWhiteSpace(fileName))
                return false;

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(fileName, json);
            return true;
        }

        public List<T> LoadData(string fileName)
        {

            string rutaCompleta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");

            if (!File.Exists(rutaCompleta))
                throw new FileNotFoundException();

            var json = File.ReadAllText(rutaCompleta);
            return JsonSerializer.Deserialize<List<T>>(json)!;
        }
    }

}

