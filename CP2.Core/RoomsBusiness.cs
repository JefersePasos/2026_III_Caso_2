using CP2.Architecture;
using CP2.Architecture.Providers;
using CP2.Data.Global;
using System.Text.Json;
using CP2.Data.Models;
using Microsoft.EntityFrameworkCore;
using CP2.COR;
using System.Globalization;
using System.Text.Json;

namespace CP2.Core;

public interface IRoomsBusiness
{
    Task<bool> SolutionIndexAsync(string code);
    Task<bool> SolutionRoom1Async(int num);
    Task<bool> SolutionRoom2Async(string code);
    Task<bool> SolutionRoom3Async(string code);
    Task<bool> SolutionRoom4Async(string code);
    Task<bool> SolutionRoom5Async();
    Task<bool> SolutionRoom6Async(int num);
    Task<bool> SolutionRoom7Async(string code);
    Task<bool> SolutionRoom8Async(string code);
    Task<bool> SolutionRoom9Async(string code);
    Task<bool> SolutionRoom10Async(string code);
    Task<bool> SolutionRoom11Async(string code);
    Task<bool> SolutionRoom12Async(string code);
    Task<bool> SolutionRoom13Async(string code);
    Task<bool> SolutionRoom14Async(string code);
    Task<bool> CanExitTheRoomsAsync();
}

public class RoomsBusiness(
    IRestProvider restProvider,
    SecureHashService secureHashService,
    IReadOnlyDictionary<int, string> roomConfigs,
    FoodbankContext context)
    : RoomsBase(restProvider, secureHashService, roomConfigs), IRoomsBusiness
{
    private readonly IRestProvider _restProvider = restProvider;

    public async Task<bool> SolutionTestAsync(string code)
    {
        // solucion aqui
        code = "test";

        // Respuesta es, valor de code = TANTO
        // codiguito aqui
        // lalalala lalalala
        // code = resultado de lalalal

        for (int i = 0; i < 10000; i++)
        {
            for (int j = 0; j < 2000; j++)
            {
                if (i == j)
                {
                    code = $"{i == j}";
                    break;
                }
            }
        }

        var resultHash = Evaluate(0, code);
        //var resultApi = await CallApiAsync("test", code);
        return (resultHash); // && resultApi);
    }
    public Task<bool> SolutionIndexAsync(string code)
    {
        string Buscar(string actual, string restantes)
        {
            if (restantes.Length == 0)
                return Evaluate(0, actual) ? actual : "";

            for (int i = 0; i < restantes.Length; i++)
            {
                string resultado = Buscar(actual + restantes[i],restantes.Remove(i, 1));

                if (resultado != "")
                    return resultado;
            }

            return "";
        }

        string respuesta = Buscar("", "VZGREKQ");

        bool esCorrecta = code.Trim().ToUpperInvariant() == respuesta;

        return Task.FromResult(esCorrecta);
    }

    public Task<bool> SolutionRoom1Async(int x)
    {
        if (x < 2 || x > 10)
            return Task.FromResult(false);

        string resultado = $"{x}{x * x}{3 * x}{x * x * x}";

        return Task.FromResult(Evaluate(1, resultado));
    }

    public Task<bool> SolutionRoom2Async(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Task.FromResult(false);

        string[] siglas = { "SRP", "OCP", "LSP", "ISP", "DIP" };
        string respuesta = string.Empty;

        foreach (string sigla in siglas)
            respuesta += sigla[0];

        return Task.FromResult(Evaluate(2, respuesta) && string.Equals(code.Trim().ToUpperInvariant(),respuesta,StringComparison.Ordinal));
    }
    public Task<bool> SolutionRoom3Async(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Task.FromResult(false);

        var hash = new SecureHashService(
            "E4A1F9B7C32D8F64A9F1C0D3B7E2A6CC4F18B92ED0C4A7F1D3B89C6A5F2E1D44"
        );

        string resultado = hash.Hash(code);

        bool final = Evaluate(3, resultado);

        return Task.FromResult(final);
    }

    public Task<bool> SolutionRoom4Async(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Task.FromResult(false);

        string[] tablero =
        {
        "PSCLCLVIGOQZXNJOLUXDPFFIE",
        "UOJNYEBSXSYAWVQTEQJKBARNU",
        "UGLOFHGWDVGWZRUXWDBKMJCCB",
        "SBGIAARSMMTBPLHGEAQJRAVOD",
        "AQOPMJSVIBDXWRABETOWPEYRB",
        "ATQGOOBACQJBFTLIWBZSUSWHZ",
        "IHUGQTRPWYCRBNQHLLLHHDNET",
        "PXKQVBGFKICAATWFVAIIRRXRA",
        "FKZHVHAVIWBPEWUUMKLFXOCEC",
        "YMCICVITHSGNIZKIMUOGYAJNY",
        "DJWQMXJCPMMWZFEKNMWIQEBCD",
        "OOIOCMPEJXTOTNKVIHDZTIGIU",
        "KZUJDHJIFWKCTXIIFMCGYUGAQ",
        "QJHBGBINNDBOCLJUOCOQFHRUS",
        "EAYJUPUJENXJNABSTRACCIONT",
        "FYLTTSMOIQFFAVJWCEBREJKHM",
        "QARSVSJTTFYEFVPLFDWKPPDHF",
        "TPFZGULQTUKNAONMPDRWMOYNZ",
        "KOEPASUMQBSJPMPHOIUKEXTFI",
        "OPXWLGIYGYIVSSMFMIBLFPHHI",
        "ELGMRPJSQABUUUACEPDBRLCHM",
        "DFPSKGIADOGWNJGLQJOSWASEV",
        "VLGECQLJVOLTCLNNXUSPTPUMH",
        "SXGSPLUJBCQGPCVBOLGZOXXXV",
        "VLTRWEQZFHGEFAHMBRQCVTJED"
    };

        string[] palabras =
        {
        "HERENCIA",
        "POLIMORFISMO",
        "ABSTRACCION",
        "ENCAPSULAMIENTO"
    };

        (int Fila, int Columna)[] direcciones =
        {
        (-1, -1), (-1, 0), (-1, 1),
        (0, -1),           (0, 1),
        (1, -1),  (1, 0),  (1, 1)
    };

        string? Buscar(string palabra, string patron)
        {
            for (int fila = 0; fila < tablero.Length; fila++)
            {
                for (int columna = 0; columna < tablero[0].Length; columna++)
                {
                    foreach (var direccion in direcciones)
                    {
                        int i = 0;

                        while (i < patron.Length)
                        {
                            int f = fila + direccion.Fila * i;
                            int c = columna + direccion.Columna * i;

                            if (f < 0 || f >= tablero.Length ||
                                c < 0 || c >= tablero[0].Length ||
                                tablero[f][c] != patron[i])
                            {
                                break;
                            }

                            i++;
                        }

                        if (i == patron.Length)
                        {
                            int filaFinal =
                                fila + direccion.Fila * (patron.Length - 1);

                            int columnaFinal =
                                columna + direccion.Columna * (patron.Length - 1);

                            return $"{palabra} {fila + 1} {(char)('A' + columna)} " +
                                   $"{filaFinal + 1} {(char)('A' + columnaFinal)}";
                        }
                    }
                }
            }

            return null;
        }

        var resultados = new List<string>();

        foreach (string palabra in palabras)
        {
            string? encontrada = Buscar(palabra, palabra);

            for (int i = 0; encontrada is null && i < palabra.Length; i++)
            {
                encontrada = Buscar(palabra, palabra.Remove(i, 1));
            }

            if (encontrada is null)
                return Task.FromResult(false);

            resultados.Add(encontrada);
        }

        string[] partes = resultados.ToArray();

        string? BuscarOrden(int posicion)
        {
            if (posicion == partes.Length)
            {
                string candidata = string.Join(",", partes);
                return Evaluate(4, candidata) ? candidata : null;
            }

            for (int i = posicion; i < partes.Length; i++)
            {
                (partes[posicion], partes[i]) =
                    (partes[i], partes[posicion]);

                string? resultado = BuscarOrden(posicion + 1);

                (partes[posicion], partes[i]) =
                    (partes[i], partes[posicion]);

                if (resultado is not null)
                    return resultado;
            }

            return null;
        }

        string? solucion = BuscarOrden(0);

        return Task.FromResult(
            solucion is not null &&
            string.Equals(code.Trim(), solucion, StringComparison.Ordinal));
        
    }

    public async Task<bool> SolutionRoom5Async()
    {
        
        var ingredientes = await context.FoodItems
            .Where(x =>
                x.Ingredients != null &&
                x.Ingredients.Contains("game") &&
                x.Price >= 6.5m &&
                x.Price <= 7m &&
                x.IsPerishable == true)
            .Select(x => x.Ingredients!)
            .ToListAsync();

        if (ingredientes.Count == 0)
            return false;

        string resultado = string.Join(", ", ingredientes);

        return Evaluate(5, resultado);
     
    }

    public Task<bool> SolutionRoom6Async(int num)
    {
        var servicio = new ValueService();
        var inicio = new MultiplyAHandler(servicio);

        inicio
            .SetNext(new MultiplyBHandler(servicio))
            .SetNext(new MultiplyCHandler(servicio))
            .SetNext(new FinalComparisonHandler(servicio));

        double resultado = inicio.Handle(1);

        return Task.FromResult(num == resultado && Evaluate(6, resultado.ToString(CultureInfo.InvariantCulture)));
    }

    public async Task<bool> SolutionRoom7Async(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        var nombres = await context.Users.Select(x => x.Name).ToListAsync();
        string? usuario = nombres.FirstOrDefault(nombre => Evaluate(7, nombre));

        return usuario is not null &&string.Equals(code.Trim(), usuario, StringComparison.Ordinal);
    }

    public Task<bool> SolutionRoom8Async(string code)
    {
        // Rechaza entradas que no sean números enteros.
        if (!int.TryParse(code, NumberStyles.Integer, CultureInfo.InvariantCulture, out int entrada))
        {
            return Task.FromResult(false);
        }

        int[] arr = { 3, 3, 6, 22, 9, 7, 1, 6, 4, 9, 3, 6, 4, 1, 1, 2, 4, 22, 22, 7, 7, 9 };

        int resultado = 0;

        // Conserva el algoritmo por bits de tu compañera.
        for (int bit = 0; bit < 32; bit++)
        {
            int cantidad = 0;

            foreach (int n in arr)
            {
                if (((n >> bit) & 1) == 1)
                    cantidad++;
            }

            if (cantidad % 3 == 1)
                resultado |= 1 << bit;
        }

        // La entrada debe coincidir con el resultado calculado.
        // También se conserva la validación del hash original.
        return Task.FromResult(entrada == resultado && Evaluate(8, resultado.ToString(CultureInfo.InvariantCulture)));
    }

    public Task<bool> SolutionRoom9Async(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Task.FromResult(false);

        string[] patrones =
        {
            "Dependency Injection",
            "dependency inection",
            "Inversion of Control",
            "Strategy",
            "Factory",
            "Adapter",
            "Decorator",
            "Observer",
            "Singleton",
            "Repository"
        };

        string? respuesta = null;
        foreach (string patron in patrones)
        {
            if (Evaluate(9, patron))
            {
                respuesta = patron;
                break;
            }
        }

        bool esCorrecta = respuesta is not null && string.Equals(code.Trim(), respuesta, StringComparison.OrdinalIgnoreCase);

        return Task.FromResult(esCorrecta);
    }

    public Task<bool> SolutionRoom10Async(string code)
    {
        string clave = "N0T_S0_WH1TE";
        bool coincideHash = Evaluate(11, clave);
        bool esCorrecta = coincideHash && string.Equals(code.Trim(), clave, StringComparison.Ordinal);
        return Task.FromResult(esCorrecta);
    }

    public async Task<bool> SolutionRoom11Async(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        try
        {
            string json = await restProvider.GetAsync("https://jsonplaceholder.typicode.com/", "posts/100");

            using var doc = JsonDocument.Parse(json);
            string titulo = doc.RootElement.GetProperty("title").GetString() ?? "";
            bool esCorrecta = code.Trim() == titulo && Evaluate(12, titulo);

            return esCorrecta;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Room 11: {ex.Message}");

            return false;
        }
    }

    public async Task<bool> SolutionRoom12Async(string code)
	{
		string[] paquetes = { "11000000", "10110010", "00110010", "00101110" };

		string ip = "";
		foreach (var p in paquetes)
		{
			ip += Convert.ToInt32(p, 2) + ".";
		}
		ip = ip.TrimEnd('.');

		await Task.CompletedTask;
		return Evaluate(13, ip);
	}
    public Task<bool> SolutionRoom13Async(string code)
    {

        const string cifrado = "OLVNRY";
        string palabra = "";

        foreach (char letra in cifrado)
        {
            palabra += (char)(letra - 3);
        }

        palabra = palabra.ToLowerInvariant();

        bool esCorrecta =code.Trim().ToLowerInvariant() == palabra && Evaluate(14, palabra);

        return Task.FromResult(esCorrecta);
    }
    public Task<bool> SolutionRoom14Async(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Task.FromResult(false);

        string[] grupos = {"01000101", "01011000", "01001001", "01010100"};

        string palabra = "";
        foreach (string grupo in grupos)
        {
            palabra += (char)Convert.ToInt32(grupo, 2);
        }

        palabra = palabra.ToLowerInvariant();

        bool esCorrecta = code.Trim().ToLowerInvariant() == palabra && Evaluate(15, palabra);

        return Task.FromResult(esCorrecta);
    }
    /*
    public async Task<bool> CanExitTheRoomsAsync()
    {
        // Same 15-puzzle payload as Views/Rooms/Room15.cshtml (id + Caesar glyph + binary).
        var tiles = new (int Id, char Sig, string Enc)[]
        {
            (15, 'Z', "01011010"),
            (3,  'L', "01001100"),
            (8,  'R', "01010010"),
            (1,  'H', "01001000"),
            (12, 'S', "01010011"),
            (6,  'R', "01010010"),
            (10, 'Q', "01010001"),
            (4,  'W', "01010111"),
            (14, 'R', "01010010"),
            (7,  'H', "01001000"),
            (11, 'Q', "01010001"),
            (2,  '[', "01011011"),
            (13, 'R', "01010010"),
            (9,  'U', "01010101"),
            (5,  'G', "01000111")
        };

        const int secretApiShift = 3;

        var code = new string(
            tiles
                .OrderBy(tile => tile.Id)
                .Take(4)
                .Select(tile => (char)Convert.ToInt32(tile.Enc, 2))
                .Select(glyph => (char)(glyph - secretApiShift))
                .ToArray()
        ).ToLowerInvariant();

        var resultHash = Evaluate(15, code);
        await Task.CompletedTask;
        return resultHash;
    }
    */
    public Task<bool> CanExitTheRoomsAsync()
    {
        var fichas = new (int Id, string Binario)[]
        {
        (15, "01011010"),
        (3,  "01001100"),
        (8,  "01010010"),
        (1,  "01001000"),
        (12, "01010011"),
        (6,  "01010010"),
        (10, "01010001"),
        (4,  "01010111"),
        (14, "01010010"),
        (7,  "01001000"),
        (11, "01010001"),
        (2,  "01011011"),
        (13, "01010010"),
        (9,  "01010101"),
        (5,  "01000111")
        };

        string palabra = "";

        foreach (var ficha in fichas.OrderBy(f => f.Id).Take(4))
        {
            char letra = (char)Convert.ToInt32(ficha.Binario, 2);
            palabra += (char)(letra - 3);
        }

        palabra = palabra.ToLowerInvariant();

        bool esCorrecta = Evaluate(15, palabra);

        return Task.FromResult(esCorrecta);
    }
}
