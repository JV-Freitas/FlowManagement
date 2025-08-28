using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FlowManagement.Utils
{
    public class JsonHelper
    {
        public static void salvarJson<T>(string path, List<T> lista )
        {
            var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true});
            File.WriteAllText(path, json);
        }

        public static List<T> LerJson<T>(string path)
        {
            if (!File.Exists(path)) return new List<T>();
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
    }
}
