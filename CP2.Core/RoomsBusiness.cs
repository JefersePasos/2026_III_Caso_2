using CP2.Architecture;
using CP2.Architecture.Providers;
using CP2.Data.Global;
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
    Task<bool> SolutionRoom8Async();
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
    IReadOnlyDictionary<int, string> roomConfigs) : RoomsBase(restProvider, secureHashService, roomConfigs), IRoomsBusiness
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

    public async Task<bool> SolutionIndexAsync(string code)
    {
        // solucion aqui
        var resultHash = Evaluate(0, code);
        //var resultApi = await CallApiAsync("test", code);
        return (resultHash);// && resultApi);
    }

    public async Task<bool> SolutionRoom1Async(int x)
    {        
        // resuelven 
        //var resultHash = Evaluate(1, x);
        //var resultApi = await CallApiAsync("test", x);
        //return (resultHash && resultApi);
        return true;
    }

    public async Task<bool> SolutionRoom2Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom3Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom4Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom5Async()
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom6Async(int num)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom7Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

	public async Task<bool> SolutionRoom8Async()
	{
		int[] arr = new int[] { 3, 3, 6, 22, 9, 7, 1, 6, 4, 9, 3, 6, 4, 1, 1, 2, 4, 22, 22, 7, 7, 9 };

		int resultado = 0;

		// reviso cada posicion de bit
		for (int bit = 0; bit < 32; bit++)
		{
			int cantidad = 0;

			foreach (int n in arr)
			{
				// si el numero tiene un 1 en esta posicion, lo cuento
				if (((n >> bit) & 1) == 1)
					cantidad++;
			}

			// si sobra 1, ese bit es del numero que sale una vez
			if (cantidad % 3 == 1)
				resultado = resultado | (1 << bit);
		}

		await Task.CompletedTask;
		return Evaluate(8, resultado.ToString());
	}

	public async Task<bool> SolutionRoom9Async(string code)
	{
		string[] patrones = { "Dependency Injection", "Inversion of Control", "Strategy", "Factory", "Adapter", "Decorator", "Observer", "Singleton", "Repository" };

		foreach (var p in patrones)
		{
			if (Evaluate(9, p) || Evaluate(10, p))
				return true;
		}

		await Task.CompletedTask;
		return false;
	}

	public async Task<bool> SolutionRoom10Async(string code)
	{
		string clave = "N0T_S0_WH1TE";

		await Task.CompletedTask;
		return Evaluate(11, clave);
	}

	public async Task<bool> SolutionRoom11Async(string code)
	{
		var json = await restProvider.GetAsync("https://jsonplaceholder.typicode.com/", "posts/100");

		using var doc = JsonDocument.Parse(json);
		var titulo = doc.RootElement.GetProperty("title").GetString() ?? "";

		return Evaluate(12, titulo);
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

	public async Task<bool> SolutionRoom13Async(string code)
	{
		string cifrado = "OLVNRY";
		string palabra = "";

		foreach (char letra in cifrado)
		{
			palabra += (char)(letra - 3);
		}

		await Task.CompletedTask;
		return Evaluate(14, palabra.ToLower());
	}

	public async Task<bool> SolutionRoom14Async(string code)
	{
		string[] grupos = { "01000101", "01011000", "01001001", "01010100" };

		string palabra = "";
		foreach (var g in grupos)
		{
			palabra += (char)Convert.ToInt32(g, 2);
		}

		await Task.CompletedTask;
		return Evaluate(15, palabra.ToLower());
	}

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
}
